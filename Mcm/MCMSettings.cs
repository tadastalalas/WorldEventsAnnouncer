using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;
using WorldEventsAnnouncer.Core;
using WorldEventsAnnouncer.Data;

namespace WorldEventsAnnouncer.Mcm;

// Compiled into WorldEventsAnnouncer.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id: changing it resets every player's saved settings.
    private const string SettingsId = "WorldEventsAnnouncerSettings";
    private const string SaveFormat = "json2";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    [SettingPropertyDropdown(Texts.Ids.NotificationSound, Order = 0, RequireRestart = false, HintText = Texts.Ids.NotificationSoundHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public Dropdown<string> NotificationSound { get; set; } = new(ModConfiguration.NotificationSounds, ModConfiguration.NotificationSoundDefaultIndex);

    [SettingPropertyBool(Texts.Ids.HideMinorFactionWars, Order = 1, RequireRestart = false, HintText = Texts.Ids.HideMinorFactionWarsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool HideMinorFactionWars { get; set; } = ModConfiguration.HideMinorFactionWarsDefault;

    [SettingPropertyBool(Texts.Ids.ShowDeaths, Order = 0, RequireRestart = false, HintText = Texts.Ids.ShowDeathsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupSections, GroupOrder = 1)]
    public bool ShowDeaths { get; set; } = ModConfiguration.ShowDeathsDefault;

    [SettingPropertyBool(Texts.Ids.ShowMarriages, Order = 1, RequireRestart = false, HintText = Texts.Ids.ShowMarriagesHint)]
    [SettingPropertyGroup(Texts.Ids.GroupSections, GroupOrder = 1)]
    public bool ShowMarriages { get; set; } = ModConfiguration.ShowMarriagesDefault;

    [SettingPropertyBool(Texts.Ids.ShowComeOfAge, Order = 2, RequireRestart = false, HintText = Texts.Ids.ShowComeOfAgeHint)]
    [SettingPropertyGroup(Texts.Ids.GroupSections, GroupOrder = 1)]
    public bool ShowComeOfAge { get; set; } = ModConfiguration.ShowComeOfAgeDefault;

    [SettingPropertyBool(Texts.Ids.ShowBirths, Order = 3, RequireRestart = false, HintText = Texts.Ids.ShowBirthsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupSections, GroupOrder = 1)]
    public bool ShowBirths { get; set; } = ModConfiguration.ShowBirthsDefault;

    [SettingPropertyBool(Texts.Ids.ShowWars, Order = 4, RequireRestart = false, HintText = Texts.Ids.ShowWarsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupSections, GroupOrder = 1)]
    public bool ShowWars { get; set; } = ModConfiguration.ShowWarsDefault;

    [SettingPropertyBool(Texts.Ids.ShowPeace, Order = 5, RequireRestart = false, HintText = Texts.Ids.ShowPeaceHint)]
    [SettingPropertyGroup(Texts.Ids.GroupSections, GroupOrder = 1)]
    public bool ShowPeace { get; set; } = ModConfiguration.ShowPeaceDefault;

    [SettingPropertyBool(Texts.Ids.ShowDefections, Order = 6, RequireRestart = false, HintText = Texts.Ids.ShowDefectionsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupSections, GroupOrder = 1)]
    public bool ShowDefections { get; set; } = ModConfiguration.ShowDefectionsDefault;

    [SettingPropertyBool(Texts.Ids.ShowKingdoms, Order = 7, RequireRestart = false, HintText = Texts.Ids.ShowKingdomsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupSections, GroupOrder = 1)]
    public bool ShowKingdoms { get; set; } = ModConfiguration.ShowKingdomsDefault;

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 2)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
}
