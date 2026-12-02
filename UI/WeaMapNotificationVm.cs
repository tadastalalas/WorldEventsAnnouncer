using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationTypes;
using TaleWorlds.Engine;
using WorldEventsAnnouncer.Data;

namespace WorldEventsAnnouncer.UI;

// Map notification icon. Clicking it plays the sound and opens the announcement popup.
public abstract class WeaMapNotificationVm : MapNotificationItemBaseVM
{
    private readonly WeaSeasonNotification _data;

    protected WeaMapNotificationVm(WeaSeasonNotification data, string identifier) : base(data)
    {
        _data = data;
        NotificationIdentifier = identifier;
        _onInspect = OnInspect;
    }

    private void OnInspect()
    {
        SoundEvent.PlaySound2D(_data.SoundEventPath);
        WeaPopupLayer.CreateAnnouncementWindowVmLayer(_data);
    }
}
