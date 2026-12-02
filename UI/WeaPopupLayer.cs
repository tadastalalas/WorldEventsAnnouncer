using System;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.ScreenSystem;
using WorldEventsAnnouncer.Data;
using WorldEventsAnnouncer.Diagnostics;

namespace WorldEventsAnnouncer.UI;

// Opens, ticks and closes the announcement popup. Pauses campaign time while it is open.
internal static class WeaPopupLayer
{
    private const string LayerName = "GauntletLayer";
    private const int LayerOrder = 1000;
    private const string MovieName = "WorldEventsAnnouncerPopup";
    private const string HotKeyCategory = "GenericPanelGameKeyCategory";
    private const string ExitHotKey = "Exit";

    private static GauntletLayer? _gauntletLayer;
    private static GauntletMovieIdentifier? _gauntletMovie;
    private static WeaPopupVm? _popupVm;
    private static ScreenBase? _screenAddedTo;
    private static CampaignTimeControlMode _previousTimeMode;
    private static bool _timeLockedByUs;
    private static bool _suspendedForEncyclopedia;

    internal static void CreateAnnouncementWindowVmLayer(WeaSeasonNotification data)
    {
        if (_gauntletLayer != null || ScreenManager.TopScreen == null)
            return;

        try
        {
            _gauntletLayer = new GauntletLayer(LayerName, LayerOrder);
            _popupVm = new WeaPopupVm(data);
            _gauntletMovie = _gauntletLayer.LoadMovie(MovieName, _popupVm);
            _gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory(HotKeyCategory));
            _gauntletLayer.InputRestrictions.SetInputRestrictions();
            _screenAddedTo = ScreenManager.TopScreen;
            _screenAddedTo.AddLayer(_gauntletLayer);
            _gauntletLayer.IsFocusLayer = true;
            ScreenManager.TrySetFocus(_gauntletLayer);
            StopTime();
        }
        catch (Exception ex)
        {
            WeaLog.Error("Announcement popup failed to open.", ex);
            ResetPopupStatics();
        }
    }

    internal static void TickPopupInput()
    {
        if (_gauntletLayer == null || _popupVm == null)
            return;

        // Encyclopedia is a layer on the same screen; hide ourselves while it is open so it is reachable.
        bool encyclopediaOpen = MapScreen.Instance?.EncyclopediaScreenManager?.IsEncyclopediaOpen == true;
        if (_suspendedForEncyclopedia)
        {
            if (!encyclopediaOpen)
                ResumeFromEncyclopedia();
            return;
        }
        if (encyclopediaOpen)
        {
            SuspendForEncyclopedia();
            return;
        }

        if (_gauntletLayer.Input.IsHotKeyReleased(ExitHotKey))
            DeletePopupVmLayer();
    }

    private static void SuspendForEncyclopedia()
    {
        _popupVm!.IsPopupVisible = false;
        _gauntletLayer!.InputRestrictions.ResetInputRestrictions();
        _gauntletLayer.IsFocusLayer = false;
        _suspendedForEncyclopedia = true;
    }

    private static void ResumeFromEncyclopedia()
    {
        _suspendedForEncyclopedia = false;
        _popupVm!.IsPopupVisible = true;
        _gauntletLayer!.InputRestrictions.SetInputRestrictions();
        _gauntletLayer.IsFocusLayer = true;
        ScreenManager.TrySetFocus(_gauntletLayer);
    }

    internal static void DeletePopupVmLayer()
    {
        if (_gauntletLayer != null)
        {
            _gauntletLayer.InputRestrictions.ResetInputRestrictions();
            _gauntletLayer.IsFocusLayer = false;
            if (_gauntletMovie != null)
                _gauntletLayer.ReleaseMovie(_gauntletMovie);
            (_screenAddedTo ?? ScreenManager.TopScreen)?.RemoveLayer(_gauntletLayer);
        }
        RestoreTime();
        ResetPopupStatics();
    }

    // Layer statics must not outlive the campaign, otherwise the popup can never reopen.
    internal static void ResetPopupStatics()
    {
        _gauntletLayer = null;
        _gauntletMovie = null;
        _popupVm = null;
        _screenAddedTo = null;
        _timeLockedByUs = false;
        _suspendedForEncyclopedia = false;
    }

    private static void StopTime()
    {
        Campaign? campaign = Campaign.Current;
        if (campaign == null || campaign.TimeControlModeLock)
            return;
        _previousTimeMode = campaign.TimeControlMode;
        campaign.TimeControlMode = CampaignTimeControlMode.Stop;
        campaign.SetTimeControlModeLock(true);
        _timeLockedByUs = true;
    }

    private static void RestoreTime()
    {
        Campaign? campaign = Campaign.Current;
        if (campaign == null || !_timeLockedByUs)
            return;
        campaign.SetTimeControlModeLock(false);
        campaign.TimeControlMode = _previousTimeMode;
    }
}
