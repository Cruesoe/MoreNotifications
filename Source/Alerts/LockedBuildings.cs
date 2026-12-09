using System;
using System.Collections.Generic;
using Verse;

namespace MoreNotifications.Alerts;

public static class LockedBuildings
{
    // Defs don't change after load, so the lists live for the session.
    private static readonly Dictionary<Type, List<ThingDef>> buildable = new Dictionary<Type, List<ThingDef>>();

    // True when research has unlocked any buildable def of this thing class, modded ones included.
    public static bool AnyUnlocked(Type thingClass)
    {
        if (!buildable.TryGetValue(thingClass, out List<ThingDef>? defs))
        {
            defs = new List<ThingDef>();
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (def.designationCategory != null && def.thingClass != null && thingClass.IsAssignableFrom(def.thingClass))
                {
                    defs.Add(def);
                }
            }

            buildable[thingClass] = defs;
        }

        // With no recognizable building, vanilla decides.
        if (defs.Count == 0)
        {
            return true;
        }

        for (int i = 0; i < defs.Count; i++)
        {
            if (defs[i].IsResearchFinished)
            {
                return true;
            }
        }

        return false;
    }
}
