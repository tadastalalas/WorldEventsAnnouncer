using SandBox.View.Map;
using TaleWorlds.ScreenSystem;
using WorldEventsAnnouncer.Data;

namespace WorldEventsAnnouncer.UI;

// WEA-FEATURE: Seasonal map notifications open the announcement popup | gate: always | Event: ScreenManager.OnPushScreen, tells the game's map notification list about the 4 season notifications
// The game adds the pending notifications of a save only after the map screen was pushed (SandBoxGameManager.OnLoadFinished), so the types are known in time.
// Every campaign and every loaded save has a new map screen with a new type list: never register only once.
internal static class MapNotificationRegistration
{
    internal static void Enable()
    {
        ScreenManager.OnPushScreen += OnPushScreen;
    }

    internal static void Disable()
    {
        ScreenManager.OnPushScreen -= OnPushScreen;
    }

    private static void OnPushScreen(ScreenBase pushedScreen)
    {
        if (pushedScreen is not MapScreen { MapNotificationView: { } view }) return;
        view.RegisterMapNotificationType(typeof(CustomWorldEventsAnnouncerAutumnMapNotification), typeof(CustomWorldEventsAnnouncerAutumnMapNotificationVm));
        view.RegisterMapNotificationType(typeof(CustomWorldEventsAnnouncerSpringMapNotification), typeof(CustomWorldEventsAnnouncerSpringMapNotificationVm));
        view.RegisterMapNotificationType(typeof(CustomWorldEventsAnnouncerSummerMapNotification), typeof(CustomWorldEventsAnnouncerSummerMapNotificationVm));
        view.RegisterMapNotificationType(typeof(CustomWorldEventsAnnouncerWinterMapNotification), typeof(CustomWorldEventsAnnouncerWinterMapNotificationVm));
    }
}
