using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace MoreNotifications.Alerts;

public class Alert_TraderPresent : Alert
{
    private readonly List<Pawn> traders = new List<Pawn>();
    private readonly List<TradeShip> ships = new List<TradeShip>();
    private readonly List<Thing> culprits = new List<Thing>();
    private readonly StringBuilder explanation = new StringBuilder();
    private int scannedFrame = -1;

    public Alert_TraderPresent()
    {
        defaultLabel = "MoreNotifications_TraderPresent".Translate();
        defaultPriority = AlertPriority.Medium;
    }

    public override TaggedString GetExplanation()
    {
        explanation.Length = 0;
        foreach (Pawn pawn in traders)
        {
            explanation.Append("  - ").Append(pawn.LabelShortCap);
            if (pawn.TraderKind != null)
            {
                explanation.Append(" (").Append(pawn.TraderKind.LabelCap).Append(')');
            }

            explanation.AppendLine();
        }

        foreach (TradeShip ship in ships)
        {
            explanation.Append("  - ").AppendLine("MoreNotifications_TraderPresentOrbital".Translate(ship.FullTitle));
        }

        return "MoreNotifications_TraderPresentDesc".Translate(explanation.ToString().TrimEndNewlines());
    }

    public override AlertReport GetReport()
    {
        if (!MoreNotificationsMod.Settings.traderPresent)
        {
            return false;
        }

        Rebuild();
        // Clicking jumps to a caravan trader, or to the comms console for an orbital ship.
        return culprits.Count > 0 ? AlertReport.CulpritsAre(culprits) : AlertReport.Inactive;
    }

    private void Rebuild()
    {
        if (scannedFrame == Time.frameCount)
        {
            return;
        }

        scannedFrame = Time.frameCount;
        traders.Clear();
        ships.Clear();
        culprits.Clear();
        List<Map> maps = Find.Maps;
        for (int i = 0; i < maps.Count; i++)
        {
            Map map = maps[i];
            if (!PlayerMaps.HasPresence(map))
            {
                continue;
            }

            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int p = 0; p < pawns.Count; p++)
            {
                Pawn pawn = pawns[p];
                if (pawn.TraderKind != null && !pawn.Dead && !pawn.Downed && !pawn.HostileTo(Faction.OfPlayer) && pawn.CanTradeNow)
                {
                    traders.Add(pawn);
                    culprits.Add(pawn);
                }
            }

            List<PassingShip>? passing = map.passingShipManager?.passingShips;
            if (passing == null || passing.Count == 0)
            {
                continue;
            }

            // Orbital ships count only on maps with a usable comms console.
            Building_CommsConsole? console = UsableCommsConsole(map);
            if (console == null)
            {
                continue;
            }

            int before = ships.Count;
            for (int s = 0; s < passing.Count; s++)
            {
                if (passing[s] is TradeShip ship && ship.CanTradeNow)
                {
                    ships.Add(ship);
                }
            }

            if (ships.Count > before)
            {
                culprits.Add(console);
            }
        }
    }

    private static Building_CommsConsole? UsableCommsConsole(Map map)
    {
        List<Building> buildings = map.listerBuildings.allBuildingsColonist;
        for (int i = 0; i < buildings.Count; i++)
        {
            if (buildings[i] is Building_CommsConsole console && console.CanUseCommsNow)
            {
                return console;
            }
        }

        return null;
    }
}
