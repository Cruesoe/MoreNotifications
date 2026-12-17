using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace MoreNotifications.Alerts;

public class Alert_InvisibleCreature : Alert_Critical
{
    private readonly List<Thing> detectors = new List<Thing>();
    private int scannedFrame = -1;

    public Alert_InvisibleCreature()
    {
        defaultLabel = "MoreNotifications_InvisibleCreatureLabel".Translate();
        defaultExplanation = "MoreNotifications_InvisibleCreatureDesc".Translate();
        requireAnomaly = true;
    }

    // The game already shows its own message when a detector triggers.
    protected override bool DoMessage => false;

    public override AlertReport GetReport()
    {
        if (!MoreNotificationsMod.Settings.invisibleCreatureAlert)
        {
            return false;
        }

        Rebuild();
        return AlertReport.CulpritsAre(detectors);
    }

    private void Rebuild()
    {
        if (scannedFrame == Time.frameCount)
        {
            return;
        }

        scannedFrame = Time.frameCount;
        detectors.Clear();
        List<Map> maps = Find.Maps;
        for (int i = 0; i < maps.Count; i++)
        {
            List<Building> buildings = maps[i].listerBuildings.allBuildingsColonist;
            for (int b = 0; b < buildings.Count; b++)
            {
                if (buildings[b] is Building_ProximityDetector detector && detector.ShouldBeLitNow())
                {
                    detectors.Add(detector);
                }
            }
        }
    }
}
