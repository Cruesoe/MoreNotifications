using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace MoreNotifications.Alerts;

public class Alert_BatteriesLow : Alert
{
    // Slower drains count as flat.
    private const float MinDrainPerTick = 1e-7f;

    private readonly List<Thing> batteries = new List<Thing>();
    private readonly List<(float Percent, int TicksLeft)> lowNets = new List<(float, int)>();
    private readonly StringBuilder explanation = new StringBuilder();
    private int scannedFrame = -1;

    public Alert_BatteriesLow()
    {
        defaultLabel = "MoreNotifications_BatteriesLow".Translate();
        defaultPriority = AlertPriority.High;
    }

    public override TaggedString GetExplanation()
    {
        explanation.Length = 0;
        foreach ((float percent, int ticksLeft) in lowNets)
        {
            string line = ticksLeft < 0
                ? "MoreNotifications_BatteriesOutLine".Translate(percent.ToString("0"))
                : "MoreNotifications_BatteriesLowLine".Translate(percent.ToString("0"), ticksLeft.ToStringTicksToPeriod());
            explanation.Append("  - ").AppendLine(line);
        }

        return "MoreNotifications_BatteriesLowDesc".Translate(explanation.ToString().TrimEndNewlines());
    }

    public override AlertReport GetReport()
    {
        if (!MoreNotificationsMod.Settings.batteriesLow)
        {
            return false;
        }

        Rebuild();
        return batteries.Count > 0 ? AlertReport.CulpritsAre(batteries) : AlertReport.Inactive;
    }

    private void Rebuild()
    {
        if (scannedFrame == Time.frameCount)
        {
            return;
        }

        scannedFrame = Time.frameCount;
        batteries.Clear();
        lowNets.Clear();
        List<Map> maps = Find.Maps;
        for (int m = 0; m < maps.Count; m++)
        {
            Map map = maps[m];
            if (!PlayerMaps.HasPresence(map))
            {
                continue;
            }

            List<PowerNet> nets = map.powerNetManager.AllNetsListForReading;
            for (int n = 0; n < nets.Count; n++)
            {
                Consider(nets[n]);
            }
        }
    }

    private void Consider(PowerNet net)
    {
        List<CompPowerBattery> comps = net.batteryComps;
        if (comps == null || comps.Count == 0)
        {
            return;
        }

        float capacity = 0f;
        for (int i = 0; i < comps.Count; i++)
        {
            capacity += comps[i].Props.storedEnergyMax;
        }

        if (capacity <= 0f)
        {
            return;
        }

        float stored = net.CurrentStoredEnergy();
        float percent = stored / capacity * 100f;
        MoreNotificationsSettings settings = MoreNotificationsMod.Settings;
        float gainPerTick = net.CurrentEnergyGainRate();
        int ticksLeft;
        if (gainPerTick >= -MinDrainPerTick)
        {
            // The game switches consumers off once batteries run dry, which stops the drain.
            if (percent > settings.batteryLowPercent || !HasStarvedParts(net))
            {
                return;
            }

            ticksLeft = -1;
        }
        else
        {
            ticksLeft = Mathf.RoundToInt(Mathf.Min(stored / -gainPerTick, GenDate.TicksPerYear));
            if (percent > settings.batteryLowPercent && ticksLeft / (float)GenDate.TicksPerHour > settings.batteryLowHours)
            {
                return;
            }
        }

        lowNets.Add((percent, ticksLeft));
        for (int i = 0; i < comps.Count; i++)
        {
            Thing parent = comps[i].parent;
            if (parent != null && !parent.Destroyed)
            {
                batteries.Add(parent);
            }
        }
    }

    private static bool HasStarvedParts(PowerNet net)
    {
        List<CompPowerTrader> parts = net.powerComps;
        for (int i = 0; i < parts.Count; i++)
        {
            CompPowerTrader part = parts[i];
            if (!part.PowerOn && part.Props.PowerConsumption > 0f && part.parent != null && FlickUtility.WantsToBeOn(part.parent) && !part.parent.IsBrokenDown())
            {
                return true;
            }
        }

        return false;
    }
}
