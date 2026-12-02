# WorldEventsAnnouncer — Features

| Feature | Gate | File |
|---|---|---|
| Records world events during each season (lord and notable deaths, marriages, came of age, births, wars, peace, allegiance changes, kingdoms founded/destroyed) and posts a map notice when the season ends | always | `Behaviors\WorldEventsBehavior.cs`, `Core\RecordFormat.cs`, `Data\WeaSeasonNotification.cs`, `Data\CustomWorldEventsAnnouncerAutumnMapNotification.cs`, `Data\CustomWorldEventsAnnouncerSpringMapNotification.cs`, `Data\CustomWorldEventsAnnouncerSummerMapNotification.cs`, `Data\CustomWorldEventsAnnouncerWinterMapNotification.cs`, `Data\CustomSaveDefiner.cs` |
| Seasonal map notification icons that open the announcement popup | always | `Patches\MapNotificationVMPatch.cs`, `UI\WeaMapNotificationVm.cs`, `UI\CustomWorldEventsAnnouncerAutumnMapNotificationVm.cs`, `UI\CustomWorldEventsAnnouncerSpringMapNotificationVm.cs`, `UI\CustomWorldEventsAnnouncerSummerMapNotificationVm.cs`, `UI\CustomWorldEventsAnnouncerWinterMapNotificationVm.cs` |
| Announcement popup: portraits, banners, player rows first, encyclopedia links, Esc/Close, time paused while open | always | `UI\WeaPopupLayer.cs`, `UI\WeaPopupVm.cs`, `UI\WeaRowVm.cs`, `_Module\GUI\` |
| Popup notification sound | setting:NotificationSound | `Data\WeaSeasonNotification.cs`, `UI\WeaMapNotificationVm.cs` |
| Hide war and peace rows with rebel clans or minor factions | setting:HideMinorFactionWars | `UI\WeaPopupVm.cs` |
| Popup sections on/off | setting:ShowDeaths, ShowMarriages, ShowComeOfAge, ShowBirths, ShowWars, ShowPeace, ShowDefections, ShowKingdoms | `UI\WeaPopupVm.cs` |
| Console commands `wea.announcement_window`, `wea.popup_current_season` | always | `Diagnostics\ConsoleCommands.cs` |
| Settings: MCM when loaded, otherwise ModConfiguration.xml | always | `Core\ModSettings.cs`, `Data\MCMSettings.cs`, `Data\ModConfiguration.cs`, `_Module\ModConfiguration.xml` |
| Log file (problems always, debug lines only when enabled) | setting:LoggingEnabled | `Diagnostics\WeaLog.cs`, `Core\ModInfo.cs` |
| Localization (English + 12 languages) | — | `Core\Texts.cs`, `_Module\ModuleData\Languages\` |
