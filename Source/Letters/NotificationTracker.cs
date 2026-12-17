using System.Collections.Generic;
using System.Text;
using MoreNotifications.Hud;
using RimWorld;
using Verse;

namespace MoreNotifications.Letters;

public class NotificationTracker : GameComponent
{
    private const int CheckInterval = 250;

    private HashSet<int> coolingEngines = new HashSet<int>();

    // Pawns already scanned and their permanent injuries, by thing ID and hediff load ID.
    private HashSet<int> scannedPawns = new HashSet<int>();
    private HashSet<int> knownInjuries = new HashSet<int>();
    private HashSet<int> knownLostParts = new HashSet<int>();

    // Set when a save from before lost parts were tracked loads, so its existing missing parts are only recorded.
    private bool lostPartsBaseline;

    private readonly HashSet<int> seenEngines = new HashSet<int>();
    private readonly HashSet<int> nextPawns = new HashSet<int>();
    private readonly HashSet<int> nextInjuries = new HashSet<int>();
    private readonly HashSet<int> nextLostParts = new HashSet<int>();
    private readonly List<Pawn> pawns = new List<Pawn>();
    private readonly List<Pawn> playerPawns = new List<Pawn>();
    private readonly List<Hediff> newInjuries = new List<Hediff>();
    private readonly StringBuilder lines = new StringBuilder();

    public NotificationTracker(Game game)
    {
        WealthReadout.Forget();
        InvisibleCreatureLetter.Forget();
    }

    public override void GameComponentTick()
    {
        if (Find.TickManager.TicksGame % CheckInterval != 0)
        {
            return;
        }

        if (ModsConfig.OdysseyActive)
        {
            CheckGravships();
        }

        CheckInjuries();
    }

    public override void ExposeData()
    {
        Scribe_Collections.Look(ref coolingEngines, "coolingEngines", LookMode.Value);
        Scribe_Collections.Look(ref scannedPawns, "scannedPawns", LookMode.Value);
        Scribe_Collections.Look(ref knownInjuries, "knownInjuries", LookMode.Value);
        Scribe_Collections.Look(ref knownLostParts, "knownLostParts", LookMode.Value);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            coolingEngines ??= new HashSet<int>();
            scannedPawns ??= new HashSet<int>();
            knownInjuries ??= new HashSet<int>();
            if (knownLostParts == null)
            {
                knownLostParts = new HashSet<int>();
                lostPartsBaseline = true;
            }
        }
    }

    private void CheckGravships()
    {
        int now = Find.TickManager.TicksGame;
        seenEngines.Clear();
        List<Map> maps = Find.Maps;
        for (int i = 0; i < maps.Count; i++)
        {
            foreach (Building_GravEngine engine in maps[i].listerBuildings.AllBuildingsColonistOfClass<Building_GravEngine>())
            {
                int id = engine.thingIDNumber;
                seenEngines.Add(id);
                if (now < engine.cooldownCompleteTick)
                {
                    coolingEngines.Add(id);
                }
                else if (coolingEngines.Remove(id) && MoreNotificationsMod.Settings.gravshipReady)
                {
                    Find.LetterStack.ReceiveLetter(
                        Keyed.Get("MoreNotifications_GravshipReadyLabel"),
                        "MoreNotifications_GravshipReadyText".Translate(engine.RenamableLabel),
                        LetterDefOf.PositiveEvent,
                        engine);
                }
            }
        }

        // An engine in flight is on no map; one missing while nothing is in flight is gone.
        if (Find.CurrentGravship == null)
        {
            coolingEngines.IntersectWith(seenEngines);
        }
    }

    private void CheckInjuries()
    {
        MoreNotificationsSettings settings = MoreNotificationsMod.Settings;
        nextPawns.Clear();
        nextInjuries.Clear();
        nextLostParts.Clear();
        pawns.Clear();
        pawns.AddRange(PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists_NoLodgers);
        pawns.AddRange(PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_PrisonersOfColony);
        playerPawns.Clear();
        playerPawns.AddRange(PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_OfPlayerFaction);
        foreach (Pawn pawn in playerPawns)
        {
            if (pawn.RaceProps.Animal && !pawn.IsQuestLodger())
            {
                pawns.Add(pawn);
            }
        }

        foreach (Pawn pawn in pawns)
        {
            if (pawn.health?.hediffSet == null || pawn.InCryptosleep)
            {
                continue;
            }

            // A pawn seen for the first time, such as a new arrival, only records what it already has.
            bool firstScan = !scannedPawns.Contains(pawn.thingIDNumber);
            nextPawns.Add(pawn.thingIDNumber);
            newInjuries.Clear();
            bool sends = settings.permanentInjury && settings.CountsPawn(pawn)
                && (settings.injuryDuringSurgery || !pawn.health.hediffSet.HasHediff(HediffDefOf.Anesthetic));
            List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
            for (int i = 0; i < hediffs.Count; i++)
            {
                if (hediffs[i] is not Hediff_Injury injury || !injury.IsPermanent() || injury.def == HediffDefOf.Scarification)
                {
                    continue;
                }

                nextInjuries.Add(injury.loadID);
                if (!firstScan && !knownInjuries.Contains(injury.loadID) && injury.Part != null
                    && sends && settings.Counts(InjuryParts.Of(injury.Part, hediffs)))
                {
                    newInjuries.Add(injury);
                }
            }

            List<Hediff_MissingPart> lost = pawn.health.hediffSet.GetMissingPartsCommonAncestors();
            for (int i = 0; i < lost.Count; i++)
            {
                Hediff_MissingPart missing = lost[i];
                nextLostParts.Add(missing.loadID);
                if (!firstScan && !lostPartsBaseline && !knownLostParts.Contains(missing.loadID) && sends && settings.injuryLostParts
                    && missing.lastInjury?.injuryProps?.useRemovedLabel != true && settings.Counts(InjuryParts.Of(missing.Part, hediffs)))
                {
                    newInjuries.Add(missing);
                }
            }

            if (newInjuries.Count > 0)
            {
                SendInjuryLetter(pawn);
            }
        }

        scannedPawns.Clear();
        scannedPawns.UnionWith(nextPawns);
        knownInjuries.Clear();
        knownInjuries.UnionWith(nextInjuries);
        knownLostParts.Clear();
        knownLostParts.UnionWith(nextLostParts);
        lostPartsBaseline = false;
    }

    private void SendInjuryLetter(Pawn pawn)
    {
        lines.Length = 0;
        foreach (Hediff injury in newInjuries)
        {
            lines.Append("  - ").Append(injury.LabelCap).Append(" (").Append(injury.Part.LabelCap).AppendLine(")");
        }

        Find.LetterStack.ReceiveLetter(
            "MoreNotifications_PermanentInjuryLabel".Translate(pawn.LabelShortCap),
            "MoreNotifications_PermanentInjuryText".Translate(pawn.Named("PAWN"), lines.ToString().TrimEndNewlines()),
            MoreNotificationsLetterDefOf.MoreNotifications_PermanentInjury,
            pawn);
    }
}
