using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;
using TaleWorlds.Localization;

namespace WorldEventsAnnouncer
{
    internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
    {
        public override string Id => "WorldEventsAnnouncerSettings";
        public override string DisplayName => new TextObject("{=WEA_mcm_name}World Events Announcer Settings").ToString();
        public override string FolderName => "WorldEventsAnnouncer";
        public override string FormatType => "json2";

        // Main settings group
        [SettingPropertyDropdown("{=WEA_mcm_sound}Popup Notification Sound", Order = 0, RequireRestart = false, HintText = "{=WEA_mcm_sound_hint}Select the sound to play for seasonal map notification popup. [Default: event:/ui/notification/quest_start]")]
        [SettingPropertyGroup("{=WEA_mcm_group_main}Main Settings")]
        public Dropdown<string> NotificationSound { get; set; } = new Dropdown<string>(
            new string[]
            {
                "event:/ui/notification/quest_start",
                "event:/ui/notification/quest_update",
                "event:/ui/notification/quest_finished",
                "event:/ui/notification/peace",
                "event:/ui/notification/war_declared"
            }, 0);
        
        [SettingPropertyBool("{=WEA_mcm_hide_minor_wars}Hide Minor Faction Wars", Order = 1, RequireRestart = false, HintText = "{=WEA_mcm_hide_minor_wars_hint}Hide war and peace rows involving rebel clans or minor factions. [Default: enabled]")]
        [SettingPropertyGroup("{=WEA_mcm_group_main}Main Settings")]
        public bool HideMinorFactionWars { get; set; } = true;

        [SettingPropertyBool("{=WEA_mcm_show_deaths}Show Deaths", Order = 0, RequireRestart = false, HintText = "{=WEA_mcm_show_deaths_hint}Show the deaths section in the seasonal announcement. [Default: enabled]")]
        [SettingPropertyGroup("{=WEA_mcm_group_sections}Announcement Sections")]
        public bool ShowDeaths { get; set; } = true;

        [SettingPropertyBool("{=WEA_mcm_show_marriages}Show Marriages", Order = 1, RequireRestart = false, HintText = "{=WEA_mcm_show_marriages_hint}Show the marriages section in the seasonal announcement. [Default: enabled]")]
        [SettingPropertyGroup("{=WEA_mcm_group_sections}Announcement Sections")]
        public bool ShowMarriages { get; set; } = true;

        [SettingPropertyBool("{=WEA_mcm_show_comeofage}Show Came Of Age", Order = 2, RequireRestart = false, HintText = "{=WEA_mcm_show_comeofage_hint}Show the came-of-age section in the seasonal announcement. [Default: enabled]")]
        [SettingPropertyGroup("{=WEA_mcm_group_sections}Announcement Sections")]
        public bool ShowComeOfAge { get; set; } = true;

        [SettingPropertyBool("{=WEA_mcm_show_births}Show Births", Order = 3, RequireRestart = false, HintText = "{=WEA_mcm_show_births_hint}Show the births section in the seasonal announcement. [Default: enabled]")]
        [SettingPropertyGroup("{=WEA_mcm_group_sections}Announcement Sections")]
        public bool ShowBirths { get; set; } = true;

        [SettingPropertyBool("{=WEA_mcm_show_wars}Show Wars", Order = 4, RequireRestart = false, HintText = "{=WEA_mcm_show_wars_hint}Show the wars section in the seasonal announcement. [Default: enabled]")]
        [SettingPropertyGroup("{=WEA_mcm_group_sections}Announcement Sections")]
        public bool ShowWars { get; set; } = true;
        
        [SettingPropertyBool("{=WEA_mcm_show_peace}Show Peace Treaties", Order = 5, RequireRestart = false, HintText = "{=WEA_mcm_show_peace_hint}Show the peace treaties section in the seasonal announcement. [Default: enabled]")]
        [SettingPropertyGroup("{=WEA_mcm_group_sections}Announcement Sections")]
        public bool ShowPeace { get; set; } = true;

        [SettingPropertyBool("{=WEA_mcm_show_defections}Show Allegiance Changes", Order = 6, RequireRestart = false, HintText = "{=WEA_mcm_show_defections_hint}Show clans that joined, left, defected or rebelled. [Default: enabled]")]
        [SettingPropertyGroup("{=WEA_mcm_group_sections}Announcement Sections")]
        public bool ShowDefections { get; set; } = true;

        [SettingPropertyBool("{=WEA_mcm_show_kingdoms}Show Kingdoms Founded/Destroyed", Order = 7, RequireRestart = false, HintText = "{=WEA_mcm_show_kingdoms_hint}Show kingdoms that were founded or destroyed. [Default: enabled]")]
        [SettingPropertyGroup("{=WEA_mcm_group_sections}Announcement Sections")]
        public bool ShowKingdoms { get; set; } = true;
    }
}