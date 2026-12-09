using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace MoreNotifications.Alerts;

public class Alert_BleedingOut : Alert_Critical
{
    private const int UrgentBleedTicks = 45000;

    private readonly List<Pawn> bleeding = new List<Pawn>();
    private readonly List<Pawn> candidates = new List<Pawn>();
    private readonly StringBuilder explanation = new StringBuilder();
    private int scannedFrame = -1;

    public Alert_BleedingOut()
    {
        defaultLabel = "MoreNotifications_BleedingOut".Translate();
    }

    protected override bool DoMessage => false;

    public override TaggedString GetExplanation()
    {
        explanation.Length = 0;
        foreach (Pawn pawn in bleeding)
        {
            int ticks = HealthUtility.TicksUntilDeathDueToBloodLoss(pawn);
            explanation.Append("  - ").Append(pawn.NameShortColored.Resolve());
            if (ticks > 0 && ticks < int.MaxValue)
            {
                explanation.Append(" (").Append(ticks.ToStringTicksToPeriod()).Append(')');
            }

            explanation.AppendLine();
        }

        return "MoreNotifications_BleedingOutDesc".Translate(explanation.ToString().TrimEndNewlines());
    }

    public override AlertReport GetReport()
    {
        if (!MoreNotificationsMod.Settings.bleedingOut)
        {
            return false;
        }

        Rebuild();
        return AlertReport.CulpritsAre(bleeding);
    }

    private void Rebuild()
    {
        if (scannedFrame == Time.frameCount)
        {
            return;
        }

        scannedFrame = Time.frameCount;
        bleeding.Clear();
        candidates.Clear();
        candidates.AddRange(PawnsFinder.AllMapsCaravansAndTravellingTransporters_AliveSpawned_FreeColonistsAndPrisoners_NoCryptosleep);
        foreach (Pawn pawn in candidates)
        {
            if (IsBleedingOut(pawn))
            {
                bleeding.Add(pawn);
            }
        }
    }

    private static bool IsBleedingOut(Pawn pawn)
    {
        if (pawn.Dead || pawn.health?.hediffSet == null || pawn.health.hediffSet.BleedRateTotal < 0.001f)
        {
            return false;
        }

        return HealthUtility.TicksUntilDeathDueToBloodLoss(pawn) < UrgentBleedTicks;
    }
}
