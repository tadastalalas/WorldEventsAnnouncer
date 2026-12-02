using System;

namespace WorldEventsAnnouncer.Data;

// Shape of ModConfiguration.xml and the only place where defaults and allowed values live (MCMSettings uses them too).
public class ModConfiguration
{
    public const string NotificationSoundQuestStart = "event:/ui/notification/quest_start";
    public const string NotificationSoundQuestUpdate = "event:/ui/notification/quest_update";
    public const string NotificationSoundQuestFinished = "event:/ui/notification/quest_finished";
    public const string NotificationSoundPeace = "event:/ui/notification/peace";
    public const string NotificationSoundWarDeclared = "event:/ui/notification/war_declared";
    public const string NotificationSoundDefault = NotificationSoundQuestStart;
    public const int NotificationSoundDefaultIndex = 0;
    public const bool HideMinorFactionWarsDefault = true;
    public const bool ShowDeathsDefault = true;
    public const bool ShowMarriagesDefault = true;
    public const bool ShowComeOfAgeDefault = true;
    public const bool ShowBirthsDefault = true;
    public const bool ShowWarsDefault = true;
    public const bool ShowPeaceDefault = true;
    public const bool ShowDefectionsDefault = true;
    public const bool ShowKingdomsDefault = true;
    public const bool LoggingEnabledDefault = false;

    // MCM saves the selected index: append only, never reorder.
    internal static readonly string[] NotificationSounds =
    [
        NotificationSoundQuestStart,
        NotificationSoundQuestUpdate,
        NotificationSoundQuestFinished,
        NotificationSoundPeace,
        NotificationSoundWarDeclared
    ];

    public MainSettingsSection MainSettings { get; set; } = new();

    public AnnouncementSectionsSection AnnouncementSections { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    internal void Clamp()
    {
        if (Array.IndexOf(NotificationSounds, MainSettings.NotificationSound) < 0)
            MainSettings.NotificationSound = NotificationSoundDefault;
    }

    public class MainSettingsSection
    {
        public string NotificationSound { get; set; } = NotificationSoundDefault;
        public bool HideMinorFactionWars { get; set; } = HideMinorFactionWarsDefault;
    }

    public class AnnouncementSectionsSection
    {
        public bool ShowDeaths { get; set; } = ShowDeathsDefault;
        public bool ShowMarriages { get; set; } = ShowMarriagesDefault;
        public bool ShowComeOfAge { get; set; } = ShowComeOfAgeDefault;
        public bool ShowBirths { get; set; } = ShowBirthsDefault;
        public bool ShowWars { get; set; } = ShowWarsDefault;
        public bool ShowPeace { get; set; } = ShowPeaceDefault;
        public bool ShowDefections { get; set; } = ShowDefectionsDefault;
        public bool ShowKingdoms { get; set; } = ShowKingdomsDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
