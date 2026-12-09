using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace MoreNotifications.Alerts;

// Hides "Need research bench" until research has made a research bench buildable.
[HarmonyPatch(typeof(AlertsReadout), "CheckAddOrRemoveAlert")]
public static class Patch_AlertsReadout_CheckAddOrRemoveAlert
{
    private static List<ThingDef>? researchBenches;

    public static void Prefix(Alert alert, ref bool forceRemove)
    {
        if (alert is Alert_NeedResearchBench && MoreNotificationsMod.Settings.hideLockedResearchBench && !AnyResearchBenchUnlocked())
        {
            forceRemove = true;
        }
    }

    private static bool AnyResearchBenchUnlocked()
    {
        // Defs don't change after load, so the list lives for the session.
        if (researchBenches == null)
        {
            researchBenches = new List<ThingDef>();
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (def.designationCategory != null && def.thingClass != null && typeof(Building_ResearchBench).IsAssignableFrom(def.thingClass))
                {
                    researchBenches.Add(def);
                }
            }
        }

        // With no recognizable bench, vanilla decides.
        if (researchBenches.Count == 0)
        {
            return true;
        }

        foreach (ThingDef bench in researchBenches)
        {
            if (bench.IsResearchFinished)
            {
                return true;
            }
        }

        return false;
    }
}
