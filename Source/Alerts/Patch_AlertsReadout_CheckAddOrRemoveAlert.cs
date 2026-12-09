using HarmonyLib;
using RimWorld;
using Verse;

namespace MoreNotifications.Alerts;

// Hides "Need research bench" and "Need batteries" until research has made one buildable.
[HarmonyPatch(typeof(AlertsReadout), "CheckAddOrRemoveAlert")]
public static class Patch_AlertsReadout_CheckAddOrRemoveAlert
{
    public static void Prefix(Alert alert, ref bool forceRemove)
    {
        MoreNotificationsSettings settings = MoreNotificationsMod.Settings;
        if ((alert is Alert_NeedResearchBench && settings.hideLockedResearchBench && !LockedBuildings.AnyUnlocked(typeof(Building_ResearchBench)))
            || (alert is Alert_NeedBatteries && settings.hideLockedBatteries && !LockedBuildings.AnyUnlocked(typeof(Building_Battery))))
        {
            forceRemove = true;
        }
    }
}
