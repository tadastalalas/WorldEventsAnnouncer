using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace WorldEventsAnnouncer.UI;

// One row of the announcement popup (GUI\Prefabs\WeaHeroRow.xml, WeaFactionRow.xml). Property names are bound by the prefabs.
public class WeaRowVm : ViewModel
{
    private const float GrayLevel = 0.5f;
    internal static readonly Color Gray = new(GrayLevel, GrayLevel, GrayLevel);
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
