using RimWorld;
using Verse;

namespace MoreNotifications.Letters;

// Set while a medical bill completes; cleared when it ends.
internal static class SurgeryLetter
{
    private static Bill? current;
    private static bool succeeded;

    public static void Begin(Bill bill)
    {
        current = bill;
        succeeded = false;
    }

    public static void MarkSucceeded(Bill? bill)
    {
        if (bill != null && bill == current)
        {
            succeeded = true;
        }
    }

    public static void End(Bill bill, Pawn? patient, Pawn? surgeon)
    {
        bool send = succeeded && bill == current;
        current = null;
        succeeded = false;
        if (!send || patient == null || surgeon == null || patient.Dead
            || !MoreNotificationsMod.Settings.surgerySucceeded || !PawnUtility.ShouldSendNotificationAbout(patient))
        {
            return;
        }

        Find.LetterStack.ReceiveLetter(
            "MoreNotifications_SurgerySucceededLabel".Translate(patient.Named("PATIENT")),
            "MoreNotifications_SurgerySucceededText".Translate(surgeon.Named("SURGEON"), patient.Named("PATIENT"), bill.recipe.Named("RECIPE")),
            LetterDefOf.PositiveEvent,
            patient);
    }
}
