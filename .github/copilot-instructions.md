WorldEventsAnnouncer: workspace instructions. They override the global file.

- <Prefix>: WEA (Wea in type names). <Root> namespace and ModuleId: WorldEventsAnnouncer.
- Logger: `Diagnostics\WeaLog.cs` (Debug / Warn / Error).
- Harmony: one patch, `Patches\MapNotificationVMPatch.cs`. `PatchAll(typeof(SubModule).Assembly)` runs in `SubModule.OnSubModuleLoad`.
- `Core\ModInfo.cs` holds the ModuleId, `HarmonyId`, file and folder names and the module root path.
- Saves: SyncData in `Behaviors\WorldEventsBehavior.cs` (the record lists, the notable death count, the current season) and the saved notification types (pending map notices are saved by the game) in `Data\CustomSaveDefiner.cs` (base id 130572222, class ids 1-5, append only).
- Saved records are `|`-joined StringIds and tags; the format lives in `Core\RecordFormat.cs` (never change a tag, field count or order).
- Multi-version: no `#if` at the moment (every API used is the same in 1.5.7, 1.4.8 and 1.4.7).
- Kept exception: HarmonyId stays "WorldEventsAnnouncerPatch" (released; already differs from the ModuleId).
- Kept exception: the MCM Id stays "WorldEventsAnnouncerSettings" (FolderName WorldEventsAnnouncer, FormatType json2), with the same property names, types and sound dropdown order. Changing them resets players' settings.
- Kept exception: existing text ids are descriptive (WEA_mcm_sound, WEA_hdr_deaths, …). Never rename them. New ids use WEA_ + 7 random characters.
- Kept exception: the SyncData keys (WEA_*), the behavior class name `WorldEventsBehavior`, the saved class names, the definer ids and the SaveableField ids are in released saves. Never rename or renumber them.
- Kept exception: the notification identifiers (custom_world_events_announcer_<season>_map_notification), the brush names in `_Module\GUI\Brushes` and the movie name WorldEventsAnnouncerPopup must match the GUI files.
- The behavior is registered in `SubModule.InitializeGameStarter` (campaign only).