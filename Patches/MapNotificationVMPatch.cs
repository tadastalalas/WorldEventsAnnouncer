using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map;
using WorldEventsAnnouncer.Data;
using WorldEventsAnnouncer.UI;

namespace WorldEventsAnnouncer.Patches;

// WEA-FEATURE: Seasonal map notifications open the announcement popup | gate: always | Postfix: registers the 4 season notification types with their view models
[HarmonyPatch(typeof(MapNotificationVM), "PopulateTypeDictionary")]
internal class MapNotificationVMPatch
{
    // Private field; re-verify the name against dnSpy for every listed game version.
    private const string ItemConstructorsField = "_itemConstructors";
    private static readonly FieldInfo? ItemConstructors = AccessTools.Field(typeof(MapNotificationVM), ItemConstructorsField);

    private static void Postfix(MapNotificationVM? __instance)
    {
        if (__instance == null)
            return;

        if (ItemConstructors?.GetValue(__instance) is not Dictionary<Type, Type> dic)
            return;

        dic[typeof(CustomWorldEventsAnnouncerAutumnMapNotification)] = typeof(CustomWorldEventsAnnouncerAutumnMapNotificationVm);
        dic[typeof(CustomWorldEventsAnnouncerSpringMapNotification)] = typeof(CustomWorldEventsAnnouncerSpringMapNotificationVm);
        dic[typeof(CustomWorldEventsAnnouncerSummerMapNotification)] = typeof(CustomWorldEventsAnnouncerSummerMapNotificationVm);
        dic[typeof(CustomWorldEventsAnnouncerWinterMapNotification)] = typeof(CustomWorldEventsAnnouncerWinterMapNotificationVm);
    }
}
