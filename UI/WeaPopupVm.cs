using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using WorldEventsAnnouncer.Behaviors;
using WorldEventsAnnouncer.Core;
using WorldEventsAnnouncer.Data;

namespace WorldEventsAnnouncer.UI;

// Announcement popup (GUI\Prefabs\WorldEventsAnnouncerPopup.xml). Rows with the player's clan/kingdom come first,
// then rows of the busiest kingdoms this season.
public class WeaPopupVm : ViewModel
{
    private const int PlayerRowSortBoost = 1_000_000;

    private string _title = string.Empty;
    private bool _isPopupVisible = true;

    [DataSourceProperty]
    public bool IsPopupVisible
    {
        get => _isPopupVisible;
        set { _isPopupVisible = value; OnPropertyChangedWithValue(value, "IsPopupVisible"); }
    }

    public WeaPopupVm(WeaSeasonNotification data)
    {
        List<string> lordDeaths = data.LordDeaths ?? [];
        List<string> marriages = data.Marriages ?? [];
        List<string> comingOfAge = data.ComingOfAge ?? [];
        List<string> births = data.Births ?? [];
        List<string> wars = data.Wars ?? [];
        List<string> peaces = data.Peaces ?? [];
        List<string> defections = data.Defections ?? [];
        List<string> kingdoms = data.Kingdoms ?? [];
        int notableDeaths = data.NotableDeathsCount;

        TextObject seasonName = WorldEventsBehavior.SeasonName(data.Season);
        PopupTitle = Texts.PopupTitle(seasonName).ToString();
        PopupSubtitle = Texts.PopupSubtitle(data.Year, seasonName).ToString();
        HasSubtitle = data.Year > 0;

        bool showDeaths = ModSettings.ShowDeaths;
        bool showMarriages = ModSettings.ShowMarriages;
        bool showComeOfAge = ModSettings.ShowComeOfAge;
        bool showBirths = ModSettings.ShowBirths;
        bool showWars = ModSettings.ShowWars;
        bool showPeace = ModSettings.ShowPeace;
        bool showDefections = ModSettings.ShowDefections;
        bool showKingdoms = ModSettings.ShowKingdoms;
        bool hideMinor = ModSettings.HideMinorFactionWars;

        string playerHeroId = Hero.MainHero?.StringId ?? string.Empty;
        string playerClanId = Clan.PlayerClan?.StringId ?? string.Empty;
        string playerKingdomId = Clan.PlayerClan?.Kingdom?.StringId ?? string.Empty;
        bool IsPlayerHero(string id) => id.Length > 0 && id == playerHeroId;
        bool IsPlayerClan(string id) => id.Length > 0 && id == playerClanId;
        bool IsPlayerFaction(string id) => id.Length > 0 && (id == playerClanId || id == playerKingdomId);
        static int Key(bool player, int total) => (player ? PlayerRowSortBoost : 0) + total;

        Dictionary<string, int> kingdomTotals = new();
        void Tally(string kingdomId)
        {
            if (kingdomId.Length == 0)
                return;
            kingdomTotals.TryGetValue(kingdomId, out int count);
            kingdomTotals[kingdomId] = count + 1;
        }
        int Total(string kingdomId) => kingdomTotals.TryGetValue(kingdomId, out int count) ? count : 0;

        for (int i = 0; i < lordDeaths.Count; i++) Tally(RecordFormat.Split(lordDeaths[i], RecordFormat.LordDeathFields)[3]);
        for (int i = 0; i < marriages.Count; i++) { string[] p = RecordFormat.Split(marriages[i], RecordFormat.MarriageFields); Tally(p[2]); Tally(p[5]); }
        for (int i = 0; i < comingOfAge.Count; i++) Tally(RecordFormat.Split(comingOfAge[i], RecordFormat.ComeOfAgeFields)[2]);
        for (int i = 0; i < births.Count; i++) Tally(RecordFormat.Split(births[i], RecordFormat.BirthFields)[1]);
        for (int i = 0; i < wars.Count; i++) { string[] p = RecordFormat.Split(wars[i], RecordFormat.FactionPairFields); Tally(p[0]); Tally(p[1]); }
        for (int i = 0; i < peaces.Count; i++) { string[] p = RecordFormat.Split(peaces[i], RecordFormat.FactionPairFields); Tally(p[0]); Tally(p[1]); }
        for (int i = 0; i < defections.Count; i++) { string[] p = RecordFormat.Split(defections[i], RecordFormat.DefectionFields); Tally(p[1]); Tally(p[2]); }
        for (int i = 0; i < kingdoms.Count; i++) Tally(RecordFormat.Split(kingdoms[i], RecordFormat.KingdomFields)[0]);

        List<WeaRowVm> deathRows = [];
        if (showDeaths)
            for (int i = 0; i < lordDeaths.Count; i++)
            {
                string[] p = RecordFormat.Split(lordDeaths[i], RecordFormat.LordDeathFields);
                Hero? hero = FindHero(p[0]);
                Hero? killer = p[1] == RecordFormat.CauseExecuted ? FindHero(p[4]) : null;
                bool player = IsPlayerClan(p[2]) || IsPlayerHero(p[0]) || (killer != null && IsPlayerHero(killer.StringId));
                deathRows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Total(p[3])),
                    IsPlayerRow = player,
                    PortraitA = Portrait(hero),
                    HasPortraitA = hero != null,
                    TextA = HeroName(hero),
                    TextASub = ClanKingdomText(p[2], p[3]),
                    TextCenter = killer != null ? Texts.CauseExecutedBy.ToString() : CauseText(p[1]),
                    PortraitB = Portrait(killer),
                    HasPortraitB = killer != null,
                    TextB = killer != null ? HeroName(killer) : string.Empty,
                    TextBSub = killer != null ? HeroClanKingdomText(killer) : string.Empty,
                    AccentColor = KingdomColor(p[3]),
                    AccentColorB = killer != null ? KingdomColor(killer.Clan?.Kingdom?.StringId ?? string.Empty) : WeaRowVm.Gray
                });
            }

        List<WeaRowVm> marriageRows = [];
        if (showMarriages)
            for (int i = 0; i < marriages.Count; i++)
            {
                string[] p = RecordFormat.Split(marriages[i], RecordFormat.MarriageFields);
                Hero? husband = FindHero(p[0]);
                Hero? wife = FindHero(p[3]);
                bool player = IsPlayerClan(p[1]) || IsPlayerClan(p[4]) || IsPlayerHero(p[0]) || IsPlayerHero(p[3]);
                marriageRows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Math.Max(Total(p[2]), Total(p[5]))),
                    IsPlayerRow = player,
                    PortraitA = Portrait(husband),
                    HasPortraitA = husband != null,
                    PortraitB = Portrait(wife),
                    HasPortraitB = wife != null,
                    TextA = HeroName(husband),
                    TextASub = ClanKingdomText(p[1], p[2]),
                    TextB = HeroName(wife),
                    TextBSub = ClanKingdomText(p[4], p[5]),
                    TextCenter = Texts.Wed.ToString(),
                    AccentColor = KingdomColor(p[2]),
                    AccentColorB = KingdomColor(p[5])
                });
            }

        List<WeaRowVm> comeOfAgeRows = [];
        if (showComeOfAge)
            for (int i = 0; i < comingOfAge.Count; i++)
            {
                string[] p = RecordFormat.Split(comingOfAge[i], RecordFormat.ComeOfAgeFields);
                Hero? hero = FindHero(p[0]);
                bool player = IsPlayerClan(p[1]) || IsPlayerHero(p[0]);
                comeOfAgeRows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Total(p[2])),
                    IsPlayerRow = player,
                    PortraitA = Portrait(hero),
                    HasPortraitA = hero != null,
                    TextA = HeroName(hero),
                    TextASub = ClanKingdomText(p[1], p[2]),
                    AccentColor = KingdomColor(p[2])
                });
            }

        List<WeaRowVm> birthRows = [];
        if (showBirths)
        {
            Dictionary<string, int> birthGroups = new();
            for (int i = 0; i < births.Count; i++)
            {
                birthGroups.TryGetValue(births[i], out int count);
                birthGroups[births[i]] = count + 1;
            }
            foreach (KeyValuePair<string, int> group in birthGroups)
            {
                string[] p = RecordFormat.Split(group.Key, RecordFormat.BirthFields);
                Hero? mother = FindHero(p[2]);
                bool player = IsPlayerClan(p[0]) || (mother != null && IsPlayerHero(mother.StringId));
                TextObject center = mother != null
                    ? (group.Value == 1 ? Texts.GaveBirth : Texts.GaveBirthMany(group.Value))
                    : (group.Value == 1 ? Texts.BornOne : Texts.BornMany(group.Value));
                birthRows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Total(p[1])),
                    IsPlayerRow = player,
                    PortraitA = Portrait(mother),
                    HasPortraitA = mother != null,
                    TextA = mother != null ? HeroName(mother) : ClanKingdomText(p[0], p[1]),
                    TextASub = mother != null ? ClanKingdomText(p[0], p[1]) : string.Empty,
                    TextCenter = center.ToString(),
                    AccentColor = KingdomColor(p[1])
                });
            }
        }

        List<WeaRowVm> FactionPairRows(List<string> records, TextObject centerText)
        {
            List<WeaRowVm> rows = [];
            string center = centerText.ToString();
            for (int i = 0; i < records.Count; i++)
            {
                string[] p = RecordFormat.Split(records[i], RecordFormat.FactionPairFields);
                if (hideMinor && p[2] == RecordFormat.MinorFlag)
                    continue;
                IFaction? a = FindFaction(p[0]);
                IFaction? b = FindFaction(p[1]);
                bool player = IsPlayerFaction(p[0]) || IsPlayerFaction(p[1]);
                rows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Math.Max(Total(p[0]), Total(p[1]))),
                    IsPlayerRow = player,
                    BannerA = FactionBanner(a),
                    HasBannerA = a != null,
                    BannerB = FactionBanner(b),
                    HasBannerB = b != null,
                    TextA = FactionName(a),
                    TextB = FactionName(b),
                    TextCenter = center,
                    AccentColor = FactionColor(a),
                    AccentColorB = FactionColor(b)
                }.WithFactions(a, b));
            }
            return rows;
        }

        List<WeaRowVm> warRows = showWars ? FactionPairRows(wars, Texts.DeclaredWar) : [];
        List<WeaRowVm> peaceRows = showPeace ? FactionPairRows(peaces, Texts.MadePeace) : [];

        List<WeaRowVm> defectionRows = [];
        if (showDefections)
            for (int i = 0; i < defections.Count; i++)
            {
                string[] p = RecordFormat.Split(defections[i], RecordFormat.DefectionFields);
                Clan? clan = FindClan(p[0]);
                Kingdom? oldKingdom = FindKingdom(p[1]);
                Kingdom? newKingdom = FindKingdom(p[2]);
                bool toNew = p[3] == RecordFormat.KindDefect || p[3] == RecordFormat.KindJoin;
                Kingdom? target = toNew ? newKingdom : oldKingdom;
                bool player = IsPlayerClan(p[0]) || IsPlayerFaction(p[1]) || IsPlayerFaction(p[2]);
                string center = p[3] switch
                {
                    RecordFormat.KindDefect => Texts.DefectedTo.ToString(),
                    RecordFormat.KindJoin => Texts.Joined.ToString(),
                    RecordFormat.KindRebel => Texts.Rebelled.ToString(),
                    _ => Texts.Left.ToString()
                };
                defectionRows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Math.Max(Total(p[1]), Total(p[2]))),
                    IsPlayerRow = player,
                    BannerA = FactionBanner(clan),
                    HasBannerA = clan != null,
                    TextA = FactionName(clan),
                    TextASub = toNew && oldKingdom != null ? Texts.FormerlyOf(oldKingdom.Name).ToString() : string.Empty,
                    BannerB = FactionBanner(target),
                    HasBannerB = target != null,
                    TextB = FactionName(target),
                    TextCenter = center,
                    AccentColor = FactionColor(clan),
                    AccentColorB = FactionColor(target)
                }.WithFactions(clan, target));
            }

        List<WeaRowVm> kingdomRows = [];
        if (showKingdoms)
            for (int i = 0; i < kingdoms.Count; i++)
            {
                string[] p = RecordFormat.Split(kingdoms[i], RecordFormat.KingdomFields);
                Kingdom? kingdom = FindKingdom(p[0]);
                bool created = p[1] == RecordFormat.KingdomCreated;
                bool player = IsPlayerFaction(p[0]);
                kingdomRows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Total(p[0])),
                    IsPlayerRow = player,
                    BannerA = FactionBanner(kingdom),
                    HasBannerA = kingdom != null,
                    TextA = FactionName(kingdom),
                    TextASub = created && kingdom?.Leader != null ? Texts.RuledBy(kingdom.Leader.Name).ToString() : string.Empty,
                    TextCenter = (created ? Texts.KingdomCreated : Texts.KingdomDestroyed).ToString(),
                    AccentColor = FactionColor(kingdom),
                    AccentColorB = WeaRowVm.Gray
                }.WithFactions(kingdom, null));
            }

        static int Compare(WeaRowVm a, WeaRowVm b) => b.SortKey.CompareTo(a.SortKey);
        deathRows.Sort(Compare);
        marriageRows.Sort(Compare);
        comeOfAgeRows.Sort(Compare);
        birthRows.Sort(Compare);
        warRows.Sort(Compare);
        peaceRows.Sort(Compare);
        defectionRows.Sort(Compare);
        kingdomRows.Sort(Compare);

        DeathRows = [.. deathRows];
        MarriageRows = [.. marriageRows];
        ComeOfAgeRows = [.. comeOfAgeRows];
        BirthRows = [.. birthRows];
        WarRows = [.. warRows];
        PeaceRows = [.. peaceRows];
        DefectionRows = [.. defectionRows];
        KingdomRows = [.. kingdomRows];

        DeathsHeaderText = Texts.DeathsHeader(deathRows.Count, notableDeaths).ToString();
        MarriagesHeaderText = Texts.MarriagesHeader(marriageRows.Count).ToString();
        ComeOfAgeHeaderText = Texts.ComeOfAgeHeader(comeOfAgeRows.Count).ToString();
        BirthsHeaderText = Texts.BirthsHeader(births.Count).ToString();
        WarsHeaderText = Texts.WarsHeader(warRows.Count).ToString();
        PeaceHeaderText = Texts.PeaceHeader(peaceRows.Count).ToString();
        DefectionsHeaderText = Texts.DefectionsHeader(defectionRows.Count).ToString();
        KingdomsHeaderText = Texts.KingdomsHeader(kingdomRows.Count).ToString();

        HasDeaths = showDeaths && (deathRows.Count > 0 || notableDeaths > 0);
        HasMarriages = marriageRows.Count > 0;
        HasComeOfAge = comeOfAgeRows.Count > 0;
        HasBirths = birthRows.Count > 0;
        HasWars = warRows.Count > 0;
        HasPeace = peaceRows.Count > 0;
        HasDefections = defectionRows.Count > 0;
        HasKingdoms = kingdomRows.Count > 0;

        IsQuietSeason = !HasDeaths && !HasMarriages && !HasComeOfAge && !HasBirths && !HasWars && !HasPeace && !HasDefections && !HasKingdoms;
        QuietSeasonText = Texts.QuietSeason.ToString();
        CloseText = Texts.Close.ToString();
    }

    public void Close() => WeaPopupLayer.DeletePopupVmLayer();

    private static string HeroName(Hero? hero) => hero?.Name?.ToString() ?? Texts.Unknown.ToString();

    private static string FactionName(IFaction? faction) => faction?.Name?.ToString() ?? Texts.Unknown.ToString();

    private static Hero? FindHero(string id) =>
        id.Length == 0 ? null : Campaign.Current?.CampaignObjectManager?.Find<Hero>(id);

    private static Clan? FindClan(string id) =>
        id.Length == 0 ? null : Campaign.Current?.CampaignObjectManager?.Find<Clan>(id) ?? MBObjectManager.Instance?.GetObject<Clan>(id);

    private static Kingdom? FindKingdom(string id) =>
        id.Length == 0 ? null : Campaign.Current?.CampaignObjectManager?.Find<Kingdom>(id) ?? MBObjectManager.Instance?.GetObject<Kingdom>(id);

    private static IFaction? FindFaction(string id) => (IFaction?)FindKingdom(id) ?? FindClan(id);

    private static HeroVM? Portrait(Hero? hero) => hero != null ? new HeroVM(hero) : null;

    private static ImageIdentifierVM? FactionBanner(IFaction? faction) =>
        faction?.Banner is Banner banner ? new BannerImageIdentifierVM(banner, true) : null;

    private static Color FactionColor(IFaction? faction) => faction switch
    {
        Kingdom kingdom => Color.FromUint(kingdom.Color),
        Clan clan => Color.FromUint(clan.Color),
        _ => WeaRowVm.Gray
    };

    private static Color KingdomColor(string kingdomId) =>
        FindKingdom(kingdomId) is Kingdom kingdom ? Color.FromUint(kingdom.Color) : WeaRowVm.Gray;

    private static string HeroClanKingdomText(Hero hero) =>
        ClanKingdomText(hero.Clan?.StringId ?? string.Empty, hero.Clan?.Kingdom?.StringId ?? string.Empty);

    private static string ClanKingdomText(string clanId, string kingdomId)
    {
        string clanName = FindClan(clanId)?.Name?.ToString() ?? Texts.Clanless.ToString();
        Kingdom? kingdom = FindKingdom(kingdomId);
        if (kingdom == null)
            return clanName;
        return Texts.ClanOfKingdom(clanName, kingdom.Name).ToString();
    }

    private static string CauseText(string cause) => cause switch
    {
        RecordFormat.CauseExecuted => Texts.CauseExecuted.ToString(),
        RecordFormat.CauseBattle => Texts.CauseBattle.ToString(),
        RecordFormat.CauseOldAge => Texts.CauseOldAge.ToString(),
        RecordFormat.CauseLabor => Texts.CauseLabor.ToString(),
        _ => Texts.CauseOther.ToString()
    };

    [DataSourceProperty] public MBBindingList<WeaRowVm> DeathRows { get; }
    [DataSourceProperty] public MBBindingList<WeaRowVm> MarriageRows { get; }
    [DataSourceProperty] public MBBindingList<WeaRowVm> ComeOfAgeRows { get; }
    [DataSourceProperty] public MBBindingList<WeaRowVm> BirthRows { get; }
    [DataSourceProperty] public MBBindingList<WeaRowVm> WarRows { get; }
    [DataSourceProperty] public MBBindingList<WeaRowVm> PeaceRows { get; }
    [DataSourceProperty] public MBBindingList<WeaRowVm> DefectionRows { get; }
    [DataSourceProperty] public MBBindingList<WeaRowVm> KingdomRows { get; }

    [DataSourceProperty] public string DeathsHeaderText { get; }
    [DataSourceProperty] public string MarriagesHeaderText { get; }
    [DataSourceProperty] public string ComeOfAgeHeaderText { get; }
    [DataSourceProperty] public string BirthsHeaderText { get; }
    [DataSourceProperty] public string WarsHeaderText { get; }
    [DataSourceProperty] public string PeaceHeaderText { get; }
    [DataSourceProperty] public string DefectionsHeaderText { get; }
    [DataSourceProperty] public string KingdomsHeaderText { get; }

    [DataSourceProperty] public bool HasDeaths { get; }
    [DataSourceProperty] public bool HasMarriages { get; }
    [DataSourceProperty] public bool HasComeOfAge { get; }
    [DataSourceProperty] public bool HasBirths { get; }
    [DataSourceProperty] public bool HasWars { get; }
    [DataSourceProperty] public bool HasPeace { get; }
    [DataSourceProperty] public bool HasDefections { get; }
    [DataSourceProperty] public bool HasKingdoms { get; }

    [DataSourceProperty] public bool IsQuietSeason { get; }
    [DataSourceProperty] public string QuietSeasonText { get; }
    [DataSourceProperty] public string CloseText { get; }
    [DataSourceProperty] public string PopupSubtitle { get; }
    [DataSourceProperty] public bool HasSubtitle { get; }

    [DataSourceProperty]
    public string PopupTitle
    {
        get => _title;
        set { _title = value; OnPropertyChangedWithValue(value, "PopupTitle"); }
    }
}
