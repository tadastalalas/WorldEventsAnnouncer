using WorldEventsAnnouncer.Data;

namespace WorldEventsAnnouncer.UI;

public class CustomWorldEventsAnnouncerSummerMapNotificationVm(CustomWorldEventsAnnouncerSummerMapNotification data)
    : WeaMapNotificationVm(data, Identifier)
{
    // Must match the brush/style name in GUI\Brushes\CustomWorldEventsAnnouncerMapNotification.xml.
    private const string Identifier = "custom_world_events_announcer_summer_map_notification";
}
