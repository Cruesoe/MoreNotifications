using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MoreNotifications.Letters;

public static class InvisibleCreatureLetter
{
    private const int MapCooldownTicks = GenDate.TicksPerHour;

    // Last letter tick by map unique ID, for the current game.
    private static readonly Dictionary<int, int> lastLetterTicks = new Dictionary<int, int>();

    public static void Forget()
    {
        lastLetterTicks.Clear();
    }

    public static void Triggered(Building_ProximityDetector detector)
    {
        Map map = detector.Map;
        if (!MoreNotificationsMod.Settings.invisibleCreatureLetter || map == null || detector.Faction != Faction.OfPlayer
            || OtherDetectorLit(map, detector))
        {
            return;
        }

        int now = Find.TickManager.TicksGame;
        if (lastLetterTicks.TryGetValue(map.uniqueID, out int last) && now - last < MapCooldownTicks)
        {
            return;
        }

        lastLetterTicks[map.uniqueID] = now;
        Find.LetterStack.ReceiveLetter(
            Keyed.Get("MoreNotifications_InvisibleCreatureLabel"),
            Keyed.Get("MoreNotifications_InvisibleCreatureDesc"),
            LetterDefOf.ThreatSmall,
            detector);
    }

    // No new letter while another detector on the map is already lit.
    private static bool OtherDetectorLit(Map map, Building_ProximityDetector detector)
    {
        List<Building> buildings = map.listerBuildings.allBuildingsColonist;
        for (int i = 0; i < buildings.Count; i++)
        {
            if (buildings[i] is Building_ProximityDetector other && other != detector && other.ShouldBeLitNow())
            {
                return true;
            }
        }

        return false;
    }
}
