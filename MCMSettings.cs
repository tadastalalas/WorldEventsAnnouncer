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
        public override string DisplayName => new TextObject("World Events Announcer Settings").ToString();
        public override string FolderName => "WorldEventsAnnouncer";
        public override string FormatType => "json2";

        // Main settings group
        [SettingPropertyDropdown("Popup Notification Sound", Order = 0, RequireRestart = false, HintText = "Select the sound to play for seasonal map notification popup. [Default: event:/ui/notification/quest_start]")]
        [SettingPropertyGroup("Main Settings")]
        public Dropdown<string> NotificationSound { get; set; } = new Dropdown<string>(
            new string[]
            {
                "event:/ui/notification/quest_start",
                "event:/ui/notification/quest_update",
                "event:/ui/notification/quest_finished",
                "event:/ui/notification/peace",
                "event:/ui/notification/war_declared"
            }, 0);
    }
}