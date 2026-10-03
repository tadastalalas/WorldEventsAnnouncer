using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MCM.Abstractions.Base.Global;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationTypes;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.SaveSystem;
using TaleWorlds.ScreenSystem;
using static TaleWorlds.CampaignSystem.CampaignTime;
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Local

namespace WorldEventsAnnouncer;

public class SubModule : MBSubModuleBase
{
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        new Harmony("WorldEventsAnnouncerPatch").PatchAll();
    }

    protected override void InitializeGameStarter(Game game, IGameStarter starterObject)
    {
        if (starterObject is CampaignGameStarter starter)
            starter.AddBehavior(new WorldEventsBehavior());
    }

    // Layer statics must not outlive the campaign, otherwise the popup can never reopen.
    public override void OnGameEnd(Game game)
    {
        base.OnGameEnd(game);
        WorldEventsBehavior.ResetPopupStatics();
    }

    protected override void OnApplicationTick(float dt)
    {
        base.OnApplicationTick(dt);
        WorldEventsBehavior.TickPopupInput();
    }
}

public class WorldEventsBehavior : CampaignBehaviorBase
{
    internal static WorldEventsBehavior? Instance { get; private set; }

    public WorldEventsBehavior() => Instance = this;

    [CommandLineFunctionality.CommandLineArgumentFunction("announcement_window", "wea")]
    public static string ConsoleShowWorldEventsAnnoncementWindow(List<string> strings)
    {
        if (Campaign.Current == null || Instance == null)
            return "Campaign is not active.";
        CreateAnnouncementWindowVmLayer(Instance.BuildNotification(Now.GetSeasonOfYear));
        return "Announcement window spawned.";
    }

    [CommandLineFunctionality.CommandLineArgumentFunction("popup_current_season", "wea")]
    public static string ConsoleShowCurrentSeasonPopup(List<string> strings)
    {
        if (Campaign.Current == null || Instance == null)
            return "Campaign is not active.";
        Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(Instance.BuildNotification(Now.GetSeasonOfYear));
        return "Popup spawned.";
    }

    private Seasons _season = Seasons.Spring;

    // Record formats (StringIds and fixed tags only, never display names):
    //  lord death:  heroId|cause|clanId|kingdomId|killerId   (cause: executed/battle/oldage/labor/other)
    //  marriage:    heroId1|clanId1|kingdomId1|heroId2|clanId2|kingdomId2
    //  came of age: heroId|clanId|kingdomId
    //  birth:       clanId|kingdomId|motherId
    //  war/peace:   factionId1|factionId2|minor               (minor: 1 if a rebel/minor clan is involved)
    //  defection:   clanId|oldKingdomId|newKingdomId|kind     (kind: defect/join/leave/rebel)
    //  kingdom:     kingdomId|kind                            (kind: created/destroyed)
    private List<string> _lordDeaths = [];
    private int _notableDeathsCount;
    private List<string> _marriages = [];
    private List<string> _comingOfAge = [];
    private List<string> _births = [];
    private List<string> _wars = [];
    private List<string> _peaces = [];
    private List<string> _defections = [];
    private List<string> _kingdoms = [];
    private static bool _suspendedForEncyclopedia;

    public override void RegisterEvents()
    {
        CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, OnNewGameCreatedEvent);
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTickEvent);
        CampaignEvents.HeroCreated.AddNonSerializedListener(this, OnHeroCreatedEvent);
        CampaignEvents.HeroComesOfAgeEvent.AddNonSerializedListener(this, OnHeroComesOfAgeEvent);
        CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, OnHeroKilledEvent);
        CampaignEvents.BeforeHeroesMarried.AddNonSerializedListener(this, OnHeroesMarriedEvent);
        CampaignEvents.WarDeclared.AddNonSerializedListener(this, OnWarDeclaredEvent);
        CampaignEvents.MakePeace.AddNonSerializedListener(this, OnMakePeaceEvent);
        CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, OnClanChangedKingdomEvent);
        CampaignEvents.KingdomCreatedEvent.AddNonSerializedListener(this, OnKingdomCreatedEvent);
        CampaignEvents.KingdomDestroyedEvent.AddNonSerializedListener(this, OnKingdomDestroyedEvent);
        CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, _ => _season = Now.GetSeasonOfYear);
    }

    private void OnNewGameCreatedEvent(CampaignGameStarter starter)
    {
        _season = Now.GetSeasonOfYear;
        ResetAllVariables();
    }

    private void OnDailyTickEvent()
    {
        if (Now.GetSeasonOfYear == _season)
            return;

        Seasons past = _season;
        _season = Now.GetSeasonOfYear;
        Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(BuildNotification(past));
        ResetAllVariables();
    }

    private WeaSeasonNotification BuildNotification(Seasons past)
    {
        TextObject description = new("{=WEA_popup_title}{SEASON} Announcement");
        description.SetTextVariable("SEASON", SeasonName(past));
        // Winter is the last season of the year; when Spring arrives the finished Winter belongs to the previous year.
        int year = past == Seasons.Winter && Now.GetSeasonOfYear == Seasons.Spring ? Now.GetYear - 1 : Now.GetYear;
        WeaSeasonNotification notice = past switch
        {
            Seasons.Autumn => new CustomWorldEventsAnnouncerAutumnMapNotification(description),
            Seasons.Summer => new CustomWorldEventsAnnouncerSummerMapNotification(description),
            Seasons.Winter => new CustomWorldEventsAnnouncerWinterMapNotification(description),
            _ => new CustomWorldEventsAnnouncerSpringMapNotification(description)
        };
        notice.Fill(year, _lordDeaths, _notableDeathsCount, _marriages, _comingOfAge, _births, _wars, _peaces, _defections, _kingdoms);
        return notice;
    }

    private void ResetAllVariables()
    {
        _lordDeaths.Clear();
        _notableDeathsCount = 0;
        _marriages.Clear();
        _comingOfAge.Clear();
        _births.Clear();
        _wars.Clear();
        _peaces.Clear();
        _defections.Clear();
        _kingdoms.Clear();
    }

    private static string ClanKingdomTag(Hero? hero) =>
        $"{hero?.Clan?.StringId ?? ""}|{hero?.Clan?.Kingdom?.StringId ?? ""}";

    private static bool IsMinor(IFaction faction) => faction is Clan clan && (clan.IsMinorFaction || clan.IsRebelClan);

    private static string FactionPairTag(IFaction a, IFaction b) =>
        $"{a.StringId}|{b.StringId}|{(IsMinor(a) || IsMinor(b) ? 1 : 0)}";

    private void OnHeroCreatedEvent(Hero hero, bool isBornNaturally)
    {
        if (!isBornNaturally)
            return;
        Clan? clan = hero.Clan ?? hero.Mother?.Clan ?? hero.Father?.Clan;
        _births.Add($"{clan?.StringId ?? ""}|{clan?.Kingdom?.StringId ?? ""}|{hero.Mother?.StringId ?? ""}");
    }

    private void OnHeroComesOfAgeEvent(Hero hero) =>
        _comingOfAge.Add($"{hero.StringId}|{ClanKingdomTag(hero)}");

    private void OnHeroKilledEvent(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification)
    {
        if (detail == KillCharacterAction.KillCharacterActionDetail.Lost)
            return;

        if (!victim.IsLord)
        {
            _notableDeathsCount++;
            return;
        }

        string cause = detail switch
        {
            KillCharacterAction.KillCharacterActionDetail.Executed => "executed",
            KillCharacterAction.KillCharacterActionDetail.ExecutionAfterMapEvent => "executed",
            KillCharacterAction.KillCharacterActionDetail.DiedInBattle => "battle",
            KillCharacterAction.KillCharacterActionDetail.DiedOfOldAge => "oldage",
            KillCharacterAction.KillCharacterActionDetail.DiedInLabor => "labor",
            _ => "other"
        };
        _lordDeaths.Add($"{victim.StringId}|{cause}|{ClanKingdomTag(victim)}|{killer?.StringId ?? ""}");
    }

    private void OnHeroesMarriedEvent(Hero husband, Hero wife, bool showNotification) =>
        _marriages.Add($"{husband.StringId}|{ClanKingdomTag(husband)}|{wife.StringId}|{ClanKingdomTag(wife)}");

    private void OnWarDeclaredEvent(IFaction faction1, IFaction faction2, DeclareWarAction.DeclareWarDetail detail) =>
        _wars.Add(FactionPairTag(faction1, faction2));

        private void OnMakePeaceEvent(IFaction faction1, IFaction faction2, MakePeaceAction.MakePeaceDetail detail) =>
        _peaces.Add(FactionPairTag(faction1, faction2));

    private void OnClanChangedKingdomEvent(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification)
    {
        string kind = detail switch
        {
            ChangeKingdomAction.ChangeKingdomActionDetail.JoinKingdomByDefection => "defect",
            ChangeKingdomAction.ChangeKingdomActionDetail.JoinKingdom => "join",
            ChangeKingdomAction.ChangeKingdomActionDetail.LeaveKingdom => "leave",
            ChangeKingdomAction.ChangeKingdomActionDetail.LeaveWithRebellion => "rebel",
            _ => ""
        };
        if (kind.Length == 0)
            return;
        _defections.Add($"{clan.StringId}|{oldKingdom?.StringId ?? ""}|{newKingdom?.StringId ?? ""}|{kind}");
    }

    private void OnKingdomCreatedEvent(Kingdom kingdom) => _kingdoms.Add($"{kingdom.StringId}|created");

    private void OnKingdomDestroyedEvent(Kingdom kingdom) => _kingdoms.Add($"{kingdom.StringId}|destroyed");

    internal static TextObject SeasonName(Seasons season) => season switch
    {
        Seasons.Spring => new TextObject("{=WEA_season_spring}Spring"),
        Seasons.Summer => new TextObject("{=WEA_season_summer}Summer"),
        Seasons.Autumn => new TextObject("{=WEA_season_autumn}Autumn"),
        _ => new TextObject("{=WEA_season_winter}Winter")
    };

    public override void SyncData(IDataStore dataStore)
    {
        dataStore.SyncData("WEA_LordDeaths", ref _lordDeaths);
        dataStore.SyncData("WEA_NotableDeathsCount", ref _notableDeathsCount);
        dataStore.SyncData("WEA_Marriages", ref _marriages);
        dataStore.SyncData("WEA_ComingOfAge", ref _comingOfAge);
        dataStore.SyncData("WEA_Births", ref _births);
        dataStore.SyncData("WEA_Wars", ref _wars);
        dataStore.SyncData("WEA_Peaces", ref _peaces);
        dataStore.SyncData("WEA_Defections", ref _defections);
        dataStore.SyncData("WEA_Kingdoms", ref _kingdoms);

        int seasonInt = (int)_season;
        dataStore.SyncData("WEA_Season", ref seasonInt);
        _season = (Seasons)seasonInt;
    }

    private static GauntletLayer? _gauntletLayer;
    private static GauntletMovieIdentifier? _gauntletMovie;
    private static WeaPopupVm? _popupVm;
    private static ScreenBase? _screenAddedTo;
    private static CampaignTimeControlMode _previousTimeMode;
    private static bool _timeLockedByUs;

    public static void CreateAnnouncementWindowVmLayer(WeaSeasonNotification data)
    {
        if (_gauntletLayer != null || ScreenManager.TopScreen == null)
            return;

        try
        {
            _gauntletLayer = new GauntletLayer("GauntletLayer", 1000);
            _popupVm = new WeaPopupVm(data);
            _gauntletMovie = _gauntletLayer.LoadMovie("WorldEventsAnnouncerPopup", _popupVm);
            _gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
            _gauntletLayer.InputRestrictions.SetInputRestrictions();
            _screenAddedTo = ScreenManager.TopScreen;
            _screenAddedTo.AddLayer(_gauntletLayer);
            _gauntletLayer.IsFocusLayer = true;
            ScreenManager.TrySetFocus(_gauntletLayer);
            StopTime();
        }
        catch (Exception ex)
        {
            InformationManager.DisplayMessage(new InformationMessage("WorldEventsAnnouncer popup failed: " + ex.Message, Colors.Red));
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

        if (_gauntletLayer.Input.IsHotKeyReleased("Exit"))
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

    public static void DeletePopupVmLayer()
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

public abstract class WeaSeasonNotification(TextObject description) : InformationData(description)
{
    [SaveableField(10)] internal int Year;
    [SaveableField(11)] internal int NotableDeathsCount;
    [SaveableField(12)] internal List<string>? LordDeaths;
    [SaveableField(13)] internal List<string>? Marriages;
    [SaveableField(14)] internal List<string>? ComingOfAge;
    [SaveableField(15)] internal List<string>? Births;
    [SaveableField(16)] internal List<string>? Wars;
    [SaveableField(17)] internal List<string>? Peaces;
    [SaveableField(18)] internal List<string>? Defections;
    [SaveableField(19)] internal List<string>? Kingdoms;

    internal abstract Seasons Season { get; }

    public override string SoundEventPath =>
        AttributeGlobalSettings<MCMSettings>.Instance?.NotificationSound.SelectedValue ?? "event:/ui/notification/quest_start";

    internal void Fill(int year, List<string> lordDeaths, int notableDeaths, List<string> marriages, List<string> comingOfAge,
        List<string> births, List<string> wars, List<string> peaces, List<string> defections, List<string> kingdoms)
    {
        Year = year;
        NotableDeathsCount = notableDeaths;
        LordDeaths = [.. lordDeaths];
        Marriages = [.. marriages];
        ComingOfAge = [.. comingOfAge];
        Births = [.. births];
        Wars = [.. wars];
        Peaces = [.. peaces];
        Defections = [.. defections];
        Kingdoms = [.. kingdoms];
    }
}

public class CustomWorldEventsAnnouncerAutumnMapNotification(TextObject description) : WeaSeasonNotification(description)
{
    internal override Seasons Season => Seasons.Autumn;
    public override TextObject TitleText => new("{=WEA_notif_autumn}Autumn Announcements!");
}

public class CustomWorldEventsAnnouncerSpringMapNotification(TextObject description) : WeaSeasonNotification(description)
{
    internal override Seasons Season => Seasons.Spring;
    public override TextObject TitleText => new("{=WEA_notif_spring}Spring Announcements!");
}

public class CustomWorldEventsAnnouncerSummerMapNotification(TextObject description) : WeaSeasonNotification(description)
{
    internal override Seasons Season => Seasons.Summer;
    public override TextObject TitleText => new("{=WEA_notif_summer}Summer Announcements!");
}

public class CustomWorldEventsAnnouncerWinterMapNotification(TextObject description) : WeaSeasonNotification(description)
{
    internal override Seasons Season => Seasons.Winter;
    public override TextObject TitleText => new("{=WEA_notif_winter}Winter Announcements!");
}

public abstract class WeaMapNotificationVm : MapNotificationItemBaseVM
{
    protected WeaMapNotificationVm(WeaSeasonNotification data, string identifier) : base(data)
    {
        NotificationIdentifier = identifier;
        _onInspect = () =>
        {
            SoundEvent.PlaySound2D(data.SoundEventPath);
            WorldEventsBehavior.CreateAnnouncementWindowVmLayer(data);
        };
    }
}

public class CustomWorldEventsAnnouncerAutumnMapNotificationVm(CustomWorldEventsAnnouncerAutumnMapNotification data)
    : WeaMapNotificationVm(data, "custom_world_events_announcer_autumn_map_notification");

public class CustomWorldEventsAnnouncerSpringMapNotificationVm(CustomWorldEventsAnnouncerSpringMapNotification data)
    : WeaMapNotificationVm(data, "custom_world_events_announcer_spring_map_notification");

public class CustomWorldEventsAnnouncerSummerMapNotificationVm(CustomWorldEventsAnnouncerSummerMapNotification data)
    : WeaMapNotificationVm(data, "custom_world_events_announcer_summer_map_notification");

public class CustomWorldEventsAnnouncerWinterMapNotificationVm(CustomWorldEventsAnnouncerWinterMapNotification data)
    : WeaMapNotificationVm(data, "custom_world_events_announcer_winter_map_notification");

[HarmonyPatch(typeof(MapNotificationVM), "PopulateTypeDictionary")]
internal class PopulateNotificationsPatch
{
    private static void Postfix(MapNotificationVM? __instance)
    {
        if (__instance == null)
            return;

        FieldInfo fieldInfo = AccessTools.Field("TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationVM:_itemConstructors");
        if (fieldInfo?.GetValue(__instance) is not Dictionary<Type, Type> dic)
            return;

        dic[typeof(CustomWorldEventsAnnouncerAutumnMapNotification)] = typeof(CustomWorldEventsAnnouncerAutumnMapNotificationVm);
        dic[typeof(CustomWorldEventsAnnouncerSpringMapNotification)] = typeof(CustomWorldEventsAnnouncerSpringMapNotificationVm);
        dic[typeof(CustomWorldEventsAnnouncerSummerMapNotification)] = typeof(CustomWorldEventsAnnouncerSummerMapNotificationVm);
        dic[typeof(CustomWorldEventsAnnouncerWinterMapNotification)] = typeof(CustomWorldEventsAnnouncerWinterMapNotificationVm);
    }
}

public class CustomSaveDefiner() : SaveableTypeDefiner(130572222)
{
    protected override void DefineClassTypes()
    {
        AddClassDefinition(typeof(CustomWorldEventsAnnouncerAutumnMapNotification), 1);
        AddClassDefinition(typeof(CustomWorldEventsAnnouncerSpringMapNotification), 2);
        AddClassDefinition(typeof(CustomWorldEventsAnnouncerSummerMapNotification), 3);
        AddClassDefinition(typeof(CustomWorldEventsAnnouncerWinterMapNotification), 4);
        AddClassDefinition(typeof(WeaSeasonNotification), 5);
    }
}