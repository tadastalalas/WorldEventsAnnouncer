using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using WorldEventsAnnouncer.Behaviors;
using WorldEventsAnnouncer.UI;
using static TaleWorlds.CampaignSystem.CampaignTime;

namespace WorldEventsAnnouncer.Diagnostics;

// WEA-FEATURE: Console commands wea.announcement_window, wea.popup_current_season (show the current season's announcement) | gate: always
// Console text is English only (diagnostics).
public static class ConsoleCommands
{
    private const string CommandGroup = "wea";
    private const string NoCampaign = "Campaign is not active.";
    private const string WindowSpawned = "Announcement window spawned.";
    private const string PopupSpawned = "Popup spawned.";

    [CommandLineFunctionality.CommandLineArgumentFunction("announcement_window", CommandGroup)]
    public static string ConsoleShowWorldEventsAnnoncementWindow(List<string> strings)
    {
        if (Campaign.Current == null || WorldEventsBehavior.Instance == null)
            return NoCampaign;
        WeaPopupLayer.CreateAnnouncementWindowVmLayer(WorldEventsBehavior.Instance.BuildNotification(Now.GetSeasonOfYear));
        return WindowSpawned;
    }

    [CommandLineFunctionality.CommandLineArgumentFunction("popup_current_season", CommandGroup)]
    public static string ConsoleShowCurrentSeasonPopup(List<string> strings)
    {
        if (Campaign.Current == null || WorldEventsBehavior.Instance == null)
            return NoCampaign;
        Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(WorldEventsBehavior.Instance.BuildNotification(Now.GetSeasonOfYear));
        return PopupSpawned;
    }
}
