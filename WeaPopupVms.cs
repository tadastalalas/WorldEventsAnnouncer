using System;
using System.Collections.Generic;
using MCM.Abstractions.Base.Global;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace WorldEventsAnnouncer;

public class WeaRowVm : ViewModel
{
    internal static readonly Color Gray = new(0.5f, 0.5f, 0.5f);
    internal int SortKey;

    private IFaction? _factionA;
    private IFaction? _factionB;

    private HeroVM? _portraitA;
    private HeroVM? _portraitB;
    private ImageIdentifierVM? _bannerA;
    private ImageIdentifierVM? _bannerB;
    private bool _hasPortraitA;
    private bool _hasPortraitB;
    private bool _hasBannerA;
    private bool _hasBannerB;
    private bool _isPlayerRow;
    private string _textA = string.Empty;
    private string _textASub = string.Empty;
    private string _textCenter = string.Empty;
    private string _textB = string.Empty;
    private string _textBSub = string.Empty;
    private Color _accentColor = Gray;
    private Color _accentColorB = Gray;

    internal WeaRowVm WithFactions(IFaction? a, IFaction? b)
    {
        _factionA = a;
        _factionB = b;
        return this;
    }

    public void ExecuteLinkA() => GoToFaction(_factionA);
    public void ExecuteLinkB() => GoToFaction(_factionB);

    private static void GoToFaction(IFaction? faction)
    {
        switch (faction)
        {
            case Kingdom kingdom: Campaign.Current?.EncyclopediaManager?.GoToLink(kingdom.EncyclopediaLink); break;
            case Clan clan: Campaign.Current?.EncyclopediaManager?.GoToLink(clan.EncyclopediaLink); break;
        }
    }

    [DataSourceProperty] public HeroVM? PortraitA { get => _portraitA; set { _portraitA = value; OnPropertyChangedWithValue(value!, "PortraitA"); } }
    [DataSourceProperty] public HeroVM? PortraitB { get => _portraitB; set { _portraitB = value; OnPropertyChangedWithValue(value!, "PortraitB"); } }
    [DataSourceProperty] public ImageIdentifierVM? BannerA { get => _bannerA; set { _bannerA = value; OnPropertyChangedWithValue(value!, "BannerA"); } }
    [DataSourceProperty] public ImageIdentifierVM? BannerB { get => _bannerB; set { _bannerB = value; OnPropertyChangedWithValue(value!, "BannerB"); } }
    [DataSourceProperty] public bool HasPortraitA { get => _hasPortraitA; set { _hasPortraitA = value; OnPropertyChangedWithValue(value, "HasPortraitA"); } }
    [DataSourceProperty] public bool HasPortraitB { get => _hasPortraitB; set { _hasPortraitB = value; OnPropertyChangedWithValue(value, "HasPortraitB"); } }
    [DataSourceProperty] public bool HasBannerA { get => _hasBannerA; set { _hasBannerA = value; OnPropertyChangedWithValue(value, "HasBannerA"); } }
    [DataSourceProperty] public bool HasBannerB { get => _hasBannerB; set { _hasBannerB = value; OnPropertyChangedWithValue(value, "HasBannerB"); } }
    [DataSourceProperty] public bool IsPlayerRow { get => _isPlayerRow; set { _isPlayerRow = value; OnPropertyChangedWithValue(value, "IsPlayerRow"); } }
    [DataSourceProperty] public string TextA { get => _textA; set { _textA = value; OnPropertyChangedWithValue(value, "TextA"); } }
    [DataSourceProperty] public string TextASub { get => _textASub; set { _textASub = value; OnPropertyChangedWithValue(value, "TextASub"); } }
    [DataSourceProperty] public string TextCenter { get => _textCenter; set { _textCenter = value; OnPropertyChangedWithValue(value, "TextCenter"); } }
    [DataSourceProperty] public string TextB { get => _textB; set { _textB = value; OnPropertyChangedWithValue(value, "TextB"); } }
    [DataSourceProperty] public string TextBSub { get => _textBSub; set { _textBSub = value; OnPropertyChangedWithValue(value, "TextBSub"); } }
    [DataSourceProperty] public Color AccentColor { get => _accentColor; set { _accentColor = value; OnPropertyChangedWithValue(value, "AccentColor"); } }
    [DataSourceProperty] public Color AccentColorB { get => _accentColorB; set { _accentColorB = value; OnPropertyChangedWithValue(value, "AccentColorB"); } }
}

public class WeaPopupVm : ViewModel
{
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
        TextObject title = new("{=WEA_popup_title}{SEASON} Announcement");
        title.SetTextVariable("SEASON", seasonName);
        PopupTitle = title.ToString();
        TextObject subtitle = new("{=WEA_popup_subtitle}Year {YEAR}, end of {SEASON}");
        subtitle.SetTextVariable("YEAR", data.Year);
        subtitle.SetTextVariable("SEASON", seasonName);
        PopupSubtitle = subtitle.ToString();
        HasSubtitle = data.Year > 0;

        MCMSettings? settings = AttributeGlobalSettings<MCMSettings>.Instance;
        bool showDeaths = settings?.ShowDeaths ?? true;
        bool showMarriages = settings?.ShowMarriages ?? true;
        bool showComeOfAge = settings?.ShowComeOfAge ?? true;
        bool showBirths = settings?.ShowBirths ?? true;
        bool showWars = settings?.ShowWars ?? true;
        bool showPeace = settings?.ShowPeace ?? true;
        bool showDefections = settings?.ShowDefections ?? true;
        bool showKingdoms = settings?.ShowKingdoms ?? true;
        bool hideMinor = settings?.HideMinorFactionWars ?? true;

        string playerHeroId = Hero.MainHero?.StringId ?? "";
        string playerClanId = Clan.PlayerClan?.StringId ?? "";
        string playerKingdomId = Clan.PlayerClan?.Kingdom?.StringId ?? "";
        bool IsPlayerHero(string id) => id.Length > 0 && id == playerHeroId;
        bool IsPlayerClan(string id) => id.Length > 0 && id == playerClanId;
        bool IsPlayerFaction(string id) => id.Length > 0 && (id == playerClanId || id == playerKingdomId);
        static int Key(bool player, int total) => (player ? 1_000_000 : 0) + total;

        Dictionary<string, int> kingdomTotals = new();
        void Tally(string kingdomId)
        {
            if (kingdomId.Length == 0)
                return;
            kingdomTotals.TryGetValue(kingdomId, out int count);
            kingdomTotals[kingdomId] = count + 1;
        }
        int Total(string kingdomId) => kingdomTotals.TryGetValue(kingdomId, out int count) ? count : 0;

        for (int i = 0; i < lordDeaths.Count; i++) Tally(Parts(lordDeaths[i], 5)[3]);
        for (int i = 0; i < marriages.Count; i++) { string[] p = Parts(marriages[i], 6); Tally(p[2]); Tally(p[5]); }
        for (int i = 0; i < comingOfAge.Count; i++) Tally(Parts(comingOfAge[i], 3)[2]);
        for (int i = 0; i < births.Count; i++) Tally(Parts(births[i], 3)[1]);
        for (int i = 0; i < wars.Count; i++) { string[] p = Parts(wars[i], 3); Tally(p[0]); Tally(p[1]); }
        for (int i = 0; i < peaces.Count; i++) { string[] p = Parts(peaces[i], 3); Tally(p[0]); Tally(p[1]); }
        for (int i = 0; i < defections.Count; i++) { string[] p = Parts(defections[i], 4); Tally(p[1]); Tally(p[2]); }
        for (int i = 0; i < kingdoms.Count; i++) Tally(Parts(kingdoms[i], 2)[0]);

        List<WeaRowVm> deathRows = [];
        if (showDeaths)
            for (int i = 0; i < lordDeaths.Count; i++)
            {
                string[] p = Parts(lordDeaths[i], 5);
                Hero? hero = FindHero(p[0]);
                Hero? killer = p[1] == "executed" ? FindHero(p[4]) : null;
                bool player = IsPlayerClan(p[2]) || IsPlayerHero(p[0]) || (killer != null && IsPlayerHero(killer.StringId));
                deathRows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Total(p[3])),
                    IsPlayerRow = player,
                    PortraitA = Portrait(hero),
                    HasPortraitA = hero != null,
                    TextA = HeroName(hero),
                    TextASub = ClanKingdomText(p[2], p[3]),
                    TextCenter = killer != null ? Str("{=WEA_cause_executed_by}executed by") : CauseText(p[1]),
                    PortraitB = Portrait(killer),
                    HasPortraitB = killer != null,
                    TextB = killer != null ? HeroName(killer) : "",
                    TextBSub = killer != null ? HeroClanKingdomText(killer) : "",
                    AccentColor = KingdomColor(p[3]),
                    AccentColorB = killer != null ? KingdomColor(killer.Clan?.Kingdom?.StringId ?? "") : WeaRowVm.Gray
                });
            }

        List<WeaRowVm> marriageRows = [];
        if (showMarriages)
            for (int i = 0; i < marriages.Count; i++)
            {
                string[] p = Parts(marriages[i], 6);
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
                    TextCenter = Str("{=WEA_wed}wed"),
                    AccentColor = KingdomColor(p[2]),
                    AccentColorB = KingdomColor(p[5])
                });
            }

        List<WeaRowVm> comeOfAgeRows = [];
        if (showComeOfAge)
            for (int i = 0; i < comingOfAge.Count; i++)
            {
                string[] p = Parts(comingOfAge[i], 3);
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
                string[] p = Parts(group.Key, 3);
                Hero? mother = FindHero(p[2]);
                bool player = IsPlayerClan(p[0]) || (mother != null && IsPlayerHero(mother.StringId));
                TextObject center = mother != null
                    ? (group.Value == 1 ? new TextObject("{=WEA_gave_birth}gave birth") : new TextObject("{=WEA_gave_birth_many}gave birth to {COUNT} children"))
                    : (group.Value == 1 ? new TextObject("{=WEA_born_one}1 child born") : new TextObject("{=WEA_born_many}{COUNT} children born"));
                center.SetTextVariable("COUNT", group.Value);
                birthRows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Total(p[1])),
                    IsPlayerRow = player,
                    PortraitA = Portrait(mother),
                    HasPortraitA = mother != null,
                    TextA = mother != null ? HeroName(mother) : ClanKingdomText(p[0], p[1]),
                    TextASub = mother != null ? ClanKingdomText(p[0], p[1]) : "",
                    TextCenter = center.ToString(),
                    AccentColor = KingdomColor(p[1])
                });
            }
        }

        List<WeaRowVm> FactionPairRows(List<string> records, string centerTemplate)
        {
            List<WeaRowVm> rows = [];
            string center = Str(centerTemplate);
            for (int i = 0; i < records.Count; i++)
            {
                string[] p = Parts(records[i], 3);
                if (hideMinor && p[2] == "1")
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

        List<WeaRowVm> warRows = showWars ? FactionPairRows(wars, "{=WEA_declared_war}declared war on") : [];
        List<WeaRowVm> peaceRows = showPeace ? FactionPairRows(peaces, "{=WEA_made_peace}made peace with") : [];

        List<WeaRowVm> defectionRows = [];
        if (showDefections)
            for (int i = 0; i < defections.Count; i++)
            {
                string[] p = Parts(defections[i], 4);
                Clan? clan = FindClan(p[0]);
                Kingdom? oldKingdom = FindKingdom(p[1]);
                Kingdom? newKingdom = FindKingdom(p[2]);
                bool toNew = p[3] == "defect" || p[3] == "join";
                Kingdom? target = toNew ? newKingdom : oldKingdom;
                bool player = IsPlayerClan(p[0]) || IsPlayerFaction(p[1]) || IsPlayerFaction(p[2]);
                string center = p[3] switch
                {
                    "defect" => Str("{=WEA_defected_to}defected to"),
                    "join" => Str("{=WEA_joined}joined"),
                    "rebel" => Str("{=WEA_rebelled}rebelled against"),
                    _ => Str("{=WEA_left}left")
                };
                defectionRows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Math.Max(Total(p[1]), Total(p[2]))),
                    IsPlayerRow = player,
                    BannerA = FactionBanner(clan),
                    HasBannerA = clan != null,
                    TextA = FactionName(clan),
                    TextASub = toNew && oldKingdom != null ? FormerlyText(oldKingdom) : "",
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
                string[] p = Parts(kingdoms[i], 2);
                Kingdom? kingdom = FindKingdom(p[0]);
                bool created = p[1] == "created";
                bool player = IsPlayerFaction(p[0]);
                kingdomRows.Add(new WeaRowVm
                {
                    SortKey = Key(player, Total(p[0])),
                    IsPlayerRow = player,
                    BannerA = FactionBanner(kingdom),
                    HasBannerA = kingdom != null,
                    TextA = FactionName(kingdom),
                    TextASub = created && kingdom?.Leader != null ? RuledByText(kingdom.Leader) : "",
                    TextCenter = Str(created ? "{=WEA_kingdom_created}was founded" : "{=WEA_kingdom_destroyed}was destroyed"),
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

        TextObject deathsHeader = notableDeaths > 0
            ? new TextObject("{=WEA_hdr_deaths_n}Lords died: {COUNT} (and {NOTABLES} notables)")
            : new TextObject("{=WEA_hdr_deaths}Lords died: {COUNT}");
        deathsHeader.SetTextVariable("COUNT", deathRows.Count);
        deathsHeader.SetTextVariable("NOTABLES", notableDeaths);
        DeathsHeaderText = deathsHeader.ToString();
        MarriagesHeaderText = HeaderText("{=WEA_hdr_marriages}Marriages: {COUNT}", marriageRows.Count);
        ComeOfAgeHeaderText = HeaderText("{=WEA_hdr_comeofage}Came of age: {COUNT}", comeOfAgeRows.Count);
        BirthsHeaderText = HeaderText("{=WEA_hdr_births}Children born: {COUNT}", births.Count);
        WarsHeaderText = HeaderText("{=WEA_hdr_wars}Wars declared: {COUNT}", warRows.Count);
        PeaceHeaderText = HeaderText("{=WEA_hdr_peace}Peace treaties: {COUNT}", peaceRows.Count);
        DefectionsHeaderText = HeaderText("{=WEA_hdr_defections}Clans changed allegiance: {COUNT}", defectionRows.Count);
        KingdomsHeaderText = HeaderText("{=WEA_hdr_kingdoms}Kingdoms risen and fallen: {COUNT}", kingdomRows.Count);

        HasDeaths = showDeaths && (deathRows.Count > 0 || notableDeaths > 0);
        HasMarriages = marriageRows.Count > 0;
        HasComeOfAge = comeOfAgeRows.Count > 0;
        HasBirths = birthRows.Count > 0;
        HasWars = warRows.Count > 0;
        HasPeace = peaceRows.Count > 0;
        HasDefections = defectionRows.Count > 0;
        HasKingdoms = kingdomRows.Count > 0;

        IsQuietSeason = !HasDeaths && !HasMarriages && !HasComeOfAge && !HasBirths && !HasWars && !HasPeace && !HasDefections && !HasKingdoms;
        QuietSeasonText = Str("{=WEA_quiet_season}A quiet season passed in Calradia. Nothing noteworthy was recorded.");
        CloseText = Str("{=WEA_close}Close");
    }

    public void Close() => WorldEventsBehavior.DeletePopupVmLayer();

    // Pads short (legacy-format) records so index access never throws.
    private static string[] Parts(string record, int count)
    {
        string[] parts = record.Split('|');
        if (parts.Length >= count)
            return parts;
        string[] padded = new string[count];
        for (int i = 0; i < count; i++)
            padded[i] = i < parts.Length ? parts[i] : "";
        return padded;
    }

    private static string Str(string template) => new TextObject(template).ToString();

    private static string HeaderText(string template, int count)
    {
        TextObject text = new(template);
        text.SetTextVariable("COUNT", count);
        return text.ToString();
    }

    private static string UnknownText() => Str("{=WEA_unknown}Unknown");

    private static string HeroName(Hero? hero) => hero?.Name?.ToString() ?? UnknownText();

    private static string FactionName(IFaction? faction) => faction?.Name?.ToString() ?? UnknownText();

    private static string FormerlyText(Kingdom kingdom)
    {
        TextObject text = new("{=WEA_formerly_of}formerly of {KINGDOM}");
        text.SetTextVariable("KINGDOM", kingdom.Name);
        return text.ToString();
    }

    private static string RuledByText(Hero leader)
    {
        TextObject text = new("{=WEA_ruled_by}ruled by {NAME}");
        text.SetTextVariable("NAME", leader.Name);
        return text.ToString();
    }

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
        ClanKingdomText(hero.Clan?.StringId ?? "", hero.Clan?.Kingdom?.StringId ?? "");

    private static string ClanKingdomText(string clanId, string kingdomId)
    {
        string clanName = FindClan(clanId)?.Name?.ToString() ?? Str("{=WEA_clanless}Clanless");
        Kingdom? kingdom = FindKingdom(kingdomId);
        if (kingdom == null)
            return clanName;
        TextObject text = new("{=WEA_clan_of_kingdom}{CLAN} of {KINGDOM}");
        text.SetTextVariable("CLAN", clanName);
        text.SetTextVariable("KINGDOM", kingdom.Name);
        return text.ToString();
    }

    private static string CauseText(string cause) => cause switch
    {
        "executed" => Str("{=WEA_cause_executed}executed"),
        "battle" => Str("{=WEA_cause_battle}fell in battle"),
        "oldage" => Str("{=WEA_cause_oldage}died of old age"),
        "labor" => Str("{=WEA_cause_labor}died in childbirth"),
        _ => Str("{=WEA_cause_other}died")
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