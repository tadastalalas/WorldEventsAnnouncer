using TaleWorlds.Localization;

namespace WorldEventsAnnouncer.Core;

internal static class Texts
{
    private const string SeasonTag = "SEASON";
    private const string YearTag = "YEAR";
    private const string CountTag = "COUNT";
    private const string NotablesTag = "NOTABLES";
    private const string ClanTag = "CLAN";
    private const string KingdomTag = "KINGDOM";
    private const string NameTag = "NAME";

    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    #region Map notifications
    public static readonly TextObject NotifSpring = new(Ids.NotifSpring);
    public static readonly TextObject NotifSummer = new(Ids.NotifSummer);
    public static readonly TextObject NotifAutumn = new(Ids.NotifAutumn);
    public static readonly TextObject NotifWinter = new(Ids.NotifWinter);
    #endregion

    #region Seasons
    public static readonly TextObject SeasonSpring = new(Ids.SeasonSpring);
    public static readonly TextObject SeasonSummer = new(Ids.SeasonSummer);
    public static readonly TextObject SeasonAutumn = new(Ids.SeasonAutumn);
    public static readonly TextObject SeasonWinter = new(Ids.SeasonWinter);
    #endregion

    #region Popup
    public static readonly TextObject Wed = new(Ids.Wed);
    public static readonly TextObject BornOne = new(Ids.BornOne);
    public static readonly TextObject GaveBirth = new(Ids.GaveBirth);
    public static readonly TextObject DeclaredWar = new(Ids.DeclaredWar);
    public static readonly TextObject MadePeace = new(Ids.MadePeace);
    public static readonly TextObject DefectedTo = new(Ids.DefectedTo);
    public static readonly TextObject Joined = new(Ids.Joined);
    public static readonly TextObject Left = new(Ids.Left);
    public static readonly TextObject Rebelled = new(Ids.Rebelled);
    public static readonly TextObject KingdomCreated = new(Ids.KingdomCreated);
    public static readonly TextObject KingdomDestroyed = new(Ids.KingdomDestroyed);
    public static readonly TextObject QuietSeason = new(Ids.QuietSeason);
    public static readonly TextObject Unknown = new(Ids.Unknown);
    public static readonly TextObject Clanless = new(Ids.Clanless);
    public static readonly TextObject CauseExecuted = new(Ids.CauseExecuted);
    public static readonly TextObject CauseExecutedBy = new(Ids.CauseExecutedBy);
    public static readonly TextObject CauseBattle = new(Ids.CauseBattle);
    public static readonly TextObject CauseOldAge = new(Ids.CauseOldAge);
    public static readonly TextObject CauseLabor = new(Ids.CauseLabor);
    public static readonly TextObject CauseOther = new(Ids.CauseOther);
    public static readonly TextObject Close = new(Ids.Close);

    internal static TextObject PopupTitle(TextObject season)
    {
        TextObject text = new(Ids.PopupTitle);
        text.SetTextVariable(SeasonTag, season);
        return text;
    }

    internal static TextObject PopupSubtitle(int year, TextObject season)
    {
        TextObject text = new(Ids.PopupSubtitle);
        text.SetTextVariable(YearTag, year);
        text.SetTextVariable(SeasonTag, season);
        return text;
    }

    internal static TextObject DeathsHeader(int count, int notables)
    {
        TextObject text = new(notables > 0 ? Ids.HdrDeathsWithNotables : Ids.HdrDeaths);
        text.SetTextVariable(CountTag, count);
        text.SetTextVariable(NotablesTag, notables);
        return text;
    }

    internal static TextObject MarriagesHeader(int count) => WithCount(Ids.HdrMarriages, count);

    internal static TextObject ComeOfAgeHeader(int count) => WithCount(Ids.HdrComeOfAge, count);

    internal static TextObject BirthsHeader(int count) => WithCount(Ids.HdrBirths, count);

    internal static TextObject WarsHeader(int count) => WithCount(Ids.HdrWars, count);

    internal static TextObject PeaceHeader(int count) => WithCount(Ids.HdrPeace, count);

    internal static TextObject DefectionsHeader(int count) => WithCount(Ids.HdrDefections, count);

    internal static TextObject KingdomsHeader(int count) => WithCount(Ids.HdrKingdoms, count);

    internal static TextObject GaveBirthMany(int count) => WithCount(Ids.GaveBirthMany, count);

    internal static TextObject BornMany(int count) => WithCount(Ids.BornMany, count);

    internal static TextObject ClanOfKingdom(string clan, TextObject kingdom)
    {
        TextObject text = new(Ids.ClanOfKingdom);
        text.SetTextVariable(ClanTag, clan);
        text.SetTextVariable(KingdomTag, kingdom);
        return text;
    }

    internal static TextObject FormerlyOf(TextObject kingdom)
    {
        TextObject text = new(Ids.FormerlyOf);
        text.SetTextVariable(KingdomTag, kingdom);
        return text;
    }

    internal static TextObject RuledBy(TextObject name)
    {
        TextObject text = new(Ids.RuledBy);
        text.SetTextVariable(NameTag, name);
        return text;
    }

    private static TextObject WithCount(string id, int count)
    {
        TextObject text = new(id);
        text.SetTextVariable(CountTag, count);
        return text;
    }
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=WEA_mcm_name}World Events Announcer Settings";
        public const string GroupMain = "{=WEA_mcm_group_main}Main Settings";
        public const string NotificationSound = "{=WEA_mcm_sound}Popup Notification Sound";
        public const string NotificationSoundHint = "{=WEA_mcm_sound_hint}Select the sound to play for seasonal map notification popup. [Default: event:/ui/notification/quest_start]";
        public const string HideMinorFactionWars = "{=WEA_mcm_hide_minor_wars}Hide Minor Faction Wars";
        public const string HideMinorFactionWarsHint = "{=WEA_mcm_hide_minor_wars_hint}Hide war and peace rows involving rebel clans or minor factions. [Default: enabled]";
        public const string GroupSections = "{=WEA_mcm_group_sections}Announcement Sections";
        public const string ShowDeaths = "{=WEA_mcm_show_deaths}Show Deaths";
        public const string ShowDeathsHint = "{=WEA_mcm_show_deaths_hint}Show the deaths section in the seasonal announcement. [Default: enabled]";
        public const string ShowMarriages = "{=WEA_mcm_show_marriages}Show Marriages";
        public const string ShowMarriagesHint = "{=WEA_mcm_show_marriages_hint}Show the marriages section in the seasonal announcement. [Default: enabled]";
        public const string ShowComeOfAge = "{=WEA_mcm_show_comeofage}Show Came Of Age";
        public const string ShowComeOfAgeHint = "{=WEA_mcm_show_comeofage_hint}Show the came-of-age section in the seasonal announcement. [Default: enabled]";
        public const string ShowBirths = "{=WEA_mcm_show_births}Show Births";
        public const string ShowBirthsHint = "{=WEA_mcm_show_births_hint}Show the births section in the seasonal announcement. [Default: enabled]";
        public const string ShowWars = "{=WEA_mcm_show_wars}Show Wars";
        public const string ShowWarsHint = "{=WEA_mcm_show_wars_hint}Show the wars section in the seasonal announcement. [Default: enabled]";
        public const string ShowPeace = "{=WEA_mcm_show_peace}Show Peace Treaties";
        public const string ShowPeaceHint = "{=WEA_mcm_show_peace_hint}Show the peace treaties section in the seasonal announcement. [Default: enabled]";
        public const string ShowDefections = "{=WEA_mcm_show_defections}Show Allegiance Changes";
        public const string ShowDefectionsHint = "{=WEA_mcm_show_defections_hint}Show clans that joined, left, defected or rebelled. [Default: enabled]";
        public const string ShowKingdoms = "{=WEA_mcm_show_kingdoms}Show Kingdoms Founded/Destroyed";
        public const string ShowKingdomsHint = "{=WEA_mcm_show_kingdoms_hint}Show kingdoms that were founded or destroyed. [Default: enabled]";
        public const string GroupTechnical = "{=WEA_k3TzQ8v}Technical settings";
        public const string LoggingEnabled = "{=WEA_Rm4xP2d}Logging for debugging";
        public const string LoggingEnabledHint = "{=WEA_bN7wYc5}Logging for debugging (English only). [Default: disabled]";
        #endregion

        #region Map notifications
        public const string NotifSpring = "{=WEA_notif_spring}Spring Announcements!";
        public const string NotifSummer = "{=WEA_notif_summer}Summer Announcements!";
        public const string NotifAutumn = "{=WEA_notif_autumn}Autumn Announcements!";
        public const string NotifWinter = "{=WEA_notif_winter}Winter Announcements!";
        #endregion

        #region Seasons
        public const string SeasonSpring = "{=WEA_season_spring}Spring";
        public const string SeasonSummer = "{=WEA_season_summer}Summer";
        public const string SeasonAutumn = "{=WEA_season_autumn}Autumn";
        public const string SeasonWinter = "{=WEA_season_winter}Winter";
        #endregion

        #region Popup
        public const string PopupTitle = "{=WEA_popup_title}{SEASON} Announcement";
        public const string PopupSubtitle = "{=WEA_popup_subtitle}Year {YEAR}, end of {SEASON}";
        public const string HdrDeaths = "{=WEA_hdr_deaths}Lords died: {COUNT}";
        public const string HdrDeathsWithNotables = "{=WEA_hdr_deaths_n}Lords died: {COUNT} (and {NOTABLES} notables)";
        public const string HdrMarriages = "{=WEA_hdr_marriages}Marriages: {COUNT}";
        public const string HdrComeOfAge = "{=WEA_hdr_comeofage}Came of age: {COUNT}";
        public const string HdrBirths = "{=WEA_hdr_births}Children born: {COUNT}";
        public const string HdrWars = "{=WEA_hdr_wars}Wars declared: {COUNT}";
        public const string HdrPeace = "{=WEA_hdr_peace}Peace treaties: {COUNT}";
        public const string HdrDefections = "{=WEA_hdr_defections}Clans changed allegiance: {COUNT}";
        public const string HdrKingdoms = "{=WEA_hdr_kingdoms}Kingdoms risen and fallen: {COUNT}";
        public const string Wed = "{=WEA_wed}wed";
        public const string BornOne = "{=WEA_born_one}1 child born";
        public const string BornMany = "{=WEA_born_many}{COUNT} children born";
        public const string GaveBirth = "{=WEA_gave_birth}gave birth";
        public const string GaveBirthMany = "{=WEA_gave_birth_many}gave birth to {COUNT} children";
        public const string DeclaredWar = "{=WEA_declared_war}declared war on";
        public const string MadePeace = "{=WEA_made_peace}made peace with";
        public const string DefectedTo = "{=WEA_defected_to}defected to";
        public const string Joined = "{=WEA_joined}joined";
        public const string Left = "{=WEA_left}left";
        public const string Rebelled = "{=WEA_rebelled}rebelled against";
        public const string FormerlyOf = "{=WEA_formerly_of}formerly of {KINGDOM}";
        public const string KingdomCreated = "{=WEA_kingdom_created}was founded";
        public const string KingdomDestroyed = "{=WEA_kingdom_destroyed}was destroyed";
        public const string RuledBy = "{=WEA_ruled_by}ruled by {NAME}";
        public const string QuietSeason = "{=WEA_quiet_season}A quiet season passed in Calradia. Nothing noteworthy was recorded.";
        public const string Unknown = "{=WEA_unknown}Unknown";
        public const string Clanless = "{=WEA_clanless}Clanless";
        public const string ClanOfKingdom = "{=WEA_clan_of_kingdom}{CLAN} of {KINGDOM}";
        public const string CauseExecuted = "{=WEA_cause_executed}executed";
        public const string CauseExecutedBy = "{=WEA_cause_executed_by}executed by";
        public const string CauseBattle = "{=WEA_cause_battle}fell in battle";
        public const string CauseOldAge = "{=WEA_cause_oldage}died of old age";
        public const string CauseLabor = "{=WEA_cause_labor}died in childbirth";
        public const string CauseOther = "{=WEA_cause_other}died";
        public const string Close = "{=WEA_close}Close";
        #endregion
    }
}
