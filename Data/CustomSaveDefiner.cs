using TaleWorlds.SaveSystem;

namespace WorldEventsAnnouncer.Data;

// Released save data: base id and class ids never change; append only.
public class CustomSaveDefiner() : SaveableTypeDefiner(130572222)
{
    protected override void DefineClassTypes()
    {
        AddClassDefinition(typeof(CustomWorldEventsAnnouncerAutumnMapNotification), 1);
        AddClassDefinition(typeof(CustomWorldEventsAnnouncerSpringMapNotification), 2);
        AddClassDefinition(typeof(CustomWorldEventsAnnouncerSummerMapNotification), 3);
        AddClassDefinition(typeof(CustomWorldEventsAnnouncerWinterMapNotification), 4);
        AddClassDefinition(typeof(WeaSeasonNotification), 5);
    }
}
