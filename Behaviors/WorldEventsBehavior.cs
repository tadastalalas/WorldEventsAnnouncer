using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Localization;
using WorldEventsAnnouncer.Core;
using WorldEventsAnnouncer.Data;
using WorldEventsAnnouncer.Diagnostics;
using static TaleWorlds.CampaignSystem.CampaignTime;

namespace WorldEventsAnnouncer.Behaviors;

// WEA-FEATURE: Seasonal world events announcement (deaths, marriages, came of age, births, wars, peace, allegiance changes, kingdoms) | gate: always
// Kept exception: the class name is the behavior's save id; never rename it.
public class WorldEventsBehavior : CampaignBehaviorBase
{
    internal static WorldEventsBehavior? Instance { get; private set; }

    public WorldEventsBehavior() => Instance = this;

    private Seasons _season = Seasons.Spring;

    // Record formats: Core\RecordFormat.cs.
    private List<string> _lordDeaths = [];
    private int _notableDeathsCount;
    private List<string> _marriages = [];
    private List<string> _comingOfAge = [];
    private List<string> _births = [];
    private List<string> _wars = [];
    private List<string> _peaces = [];
    private List<string> _defections = [];
    private List<string> _kingdoms = [];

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
        CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, OnGameLoadedEvent);
    }

    private void OnNewGameCreatedEvent(CampaignGameStarter starter)
    {
        _season = Now.GetSeasonOfYear;
        ResetAllVariables();
    }

    private void OnGameLoadedEvent(CampaignGameStarter starter) => _season = Now.GetSeasonOfYear;

    private void OnDailyTickEvent()
    {
        if (Now.GetSeasonOfYear == _season)
            return;

        Seasons past = _season;
        _season = Now.GetSeasonOfYear;
        Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(BuildNotification(past));
        if (ModSettings.LoggingEnabled)
            WeaLog.Debug("Posted the " + past + " announcement: " + _lordDeaths.Count + " lord deaths, " + _notableDeathsCount + " notable deaths, "
                         + _marriages.Count + " marriages, " + _comingOfAge.Count + " came of age, " + _births.Count + " births, " + _wars.Count + " wars, "
                         + _peaces.Count + " peace treaties, " + _defections.Count + " allegiance changes, " + _kingdoms.Count + " kingdom changes.");
        ResetAllVariables();
    }

    internal WeaSeasonNotification BuildNotification(Seasons past)
    {
        TextObject description = Texts.PopupTitle(SeasonName(past));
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

    private static string ClanId(Hero? hero) => hero?.Clan?.StringId ?? string.Empty;

    private static string KingdomId(Hero? hero) => hero?.Clan?.Kingdom?.StringId ?? string.Empty;

    private static bool IsMinor(IFaction faction) => faction is Clan clan && (clan.IsMinorFaction || clan.IsRebelClan);

    private static string FactionPairRecord(IFaction a, IFaction b) =>
        RecordFormat.Join(a.StringId, b.StringId, IsMinor(a) || IsMinor(b) ? RecordFormat.MinorFlag : RecordFormat.NotMinorFlag);

    private void OnHeroCreatedEvent(Hero hero, bool isBornNaturally)
    {
        if (!isBornNaturally)
            return;
        Clan? clan = hero.Clan ?? hero.Mother?.Clan ?? hero.Father?.Clan;
        _births.Add(RecordFormat.Join(clan?.StringId ?? string.Empty, clan?.Kingdom?.StringId ?? string.Empty, hero.Mother?.StringId ?? string.Empty));
    }

    private void OnHeroComesOfAgeEvent(Hero hero) =>
        _comingOfAge.Add(RecordFormat.Join(hero.StringId, ClanId(hero), KingdomId(hero)));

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
            KillCharacterAction.KillCharacterActionDetail.Executed => RecordFormat.CauseExecuted,
            KillCharacterAction.KillCharacterActionDetail.ExecutionAfterMapEvent => RecordFormat.CauseExecuted,
            KillCharacterAction.KillCharacterActionDetail.DiedInBattle => RecordFormat.CauseBattle,
            KillCharacterAction.KillCharacterActionDetail.DiedOfOldAge => RecordFormat.CauseOldAge,
            KillCharacterAction.KillCharacterActionDetail.DiedInLabor => RecordFormat.CauseLabor,
            _ => RecordFormat.CauseOther
        };
        _lordDeaths.Add(RecordFormat.Join(victim.StringId, cause, ClanId(victim), KingdomId(victim), killer?.StringId ?? string.Empty));
    }

    private void OnHeroesMarriedEvent(Hero husband, Hero wife, bool showNotification) =>
        _marriages.Add(RecordFormat.Join(husband.StringId, ClanId(husband), KingdomId(husband), wife.StringId, ClanId(wife), KingdomId(wife)));

    private void OnWarDeclaredEvent(IFaction faction1, IFaction faction2, DeclareWarAction.DeclareWarDetail detail) =>
        _wars.Add(FactionPairRecord(faction1, faction2));

    private void OnMakePeaceEvent(IFaction faction1, IFaction faction2, MakePeaceAction.MakePeaceDetail detail) =>
        _peaces.Add(FactionPairRecord(faction1, faction2));

    private void OnClanChangedKingdomEvent(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification)
    {
        string kind = detail switch
        {
            ChangeKingdomAction.ChangeKingdomActionDetail.JoinKingdomByDefection => RecordFormat.KindDefect,
            ChangeKingdomAction.ChangeKingdomActionDetail.JoinKingdom => RecordFormat.KindJoin,
            ChangeKingdomAction.ChangeKingdomActionDetail.LeaveKingdom => RecordFormat.KindLeave,
            ChangeKingdomAction.ChangeKingdomActionDetail.LeaveWithRebellion => RecordFormat.KindRebel,
            _ => string.Empty
        };
        if (kind.Length == 0)
            return;
        _defections.Add(RecordFormat.Join(clan.StringId, oldKingdom?.StringId ?? string.Empty, newKingdom?.StringId ?? string.Empty, kind));
    }

    private void OnKingdomCreatedEvent(Kingdom kingdom) => _kingdoms.Add(RecordFormat.Join(kingdom.StringId, RecordFormat.KingdomCreated));

    private void OnKingdomDestroyedEvent(Kingdom kingdom) => _kingdoms.Add(RecordFormat.Join(kingdom.StringId, RecordFormat.KingdomDestroyed));

    internal static TextObject SeasonName(Seasons season) => season switch
    {
        Seasons.Spring => Texts.SeasonSpring,
        Seasons.Summer => Texts.SeasonSummer,
        Seasons.Autumn => Texts.SeasonAutumn,
        _ => Texts.SeasonWinter
    };

    // Kept exception (released save keys, predate the wea_<field> rule): WEA_LordDeaths, WEA_NotableDeathsCount, WEA_Marriages,
    // WEA_ComingOfAge, WEA_Births, WEA_Wars, WEA_Peaces, WEA_Defections, WEA_Kingdoms, WEA_Season.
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
}
