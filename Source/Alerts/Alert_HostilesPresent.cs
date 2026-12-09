using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace MoreNotifications.Alerts;

public class Alert_HostilesPresent : Alert_Critical
{
    private readonly List<Thing> hostiles = new List<Thing>();
    private readonly Dictionary<string, int> counts = new Dictionary<string, int>();
    private readonly StringBuilder explanation = new StringBuilder();
    private int scannedFrame = -1;

    public Alert_HostilesPresent()
    {
        defaultLabel = "MoreNotifications_HostilesPresent".Translate();
    }

    protected override bool DoMessage => false;

    public override TaggedString GetExplanation()
    {
        counts.Clear();
        foreach (Thing thing in hostiles)
        {
            string label = thing.LabelCap;
            counts[label] = counts.TryGetValue(label, out int count) ? count + 1 : 1;
        }

        explanation.Length = 0;
        foreach (KeyValuePair<string, int> entry in counts)
        {
            explanation.Append("  - ").Append(entry.Key);
            if (entry.Value > 1)
            {
                explanation.Append(" x").Append(entry.Value);
            }

            explanation.AppendLine();
        }

        return "MoreNotifications_HostilesPresentDesc".Translate(explanation.ToString().TrimEndNewlines());
    }

    public override AlertReport GetReport()
    {
        if (!MoreNotificationsMod.Settings.hostilesPresent)
        {
            return false;
        }

        Rebuild();
        return AlertReport.CulpritsAre(hostiles);
    }

    private void Rebuild()
    {
        if (scannedFrame == Time.frameCount)
        {
            return;
        }

        scannedFrame = Time.frameCount;
        hostiles.Clear();
        List<Map> maps = Find.Maps;
        for (int i = 0; i < maps.Count; i++)
        {
            Map map = maps[i];
            if (!PlayerMaps.HasPresence(map))
            {
                continue;
            }

            foreach (IAttackTarget target in map.attackTargetsCache.TargetsHostileToColony)
            {
                Thing thing = target.Thing;
                if (thing != null && !thing.Destroyed && GenHostility.IsActiveThreatToPlayer(target, canBeFogged: true))
                {
                    hostiles.Add(thing);
                }
            }
        }
    }
}
