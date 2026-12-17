using MoreNotifications.Letters;
using Verse;

namespace MoreNotifications;

public class MoreNotificationsSettings : ModSettings
{
    public const float DefaultBatteryLowPercent = 20f;
    public const float DefaultBatteryLowHours = 6f;

    public bool hostilesPresent = true;
    public bool bleedingOut = true;
    public bool traderPresent = true;
    public bool batteriesLow = true;
    public bool invisibleCreatureAlert = true;
    public float batteryLowPercent = DefaultBatteryLowPercent;
    public float batteryLowHours = DefaultBatteryLowHours;
    public bool hideLockedResearchBench = true;
    public bool hideLockedBatteries = true;

    public bool gravshipReady = true;
    public bool invisibleCreatureLetter = true;
    public bool permanentInjury = true;
    public bool injuryColonists = true;
    public bool injuryPrisoners = true;
    public bool injuryAnimals = true;
    public bool injuryLostParts = true;
    public bool injuryDuringSurgery;
    public bool injuryBrain = true;
    public bool injuryEyes = true;
    public bool injuryEars = true;
    public bool injuryOrgans = true;
    public bool injuryLimbs = true;
    public bool injuryDigits;
    public bool injuryOther;
    public bool surgerySucceeded = true;

    public bool wealthReadout = true;

    public override void ExposeData()
    {
        Scribe_Values.Look(ref hostilesPresent, "hostilesPresent", true);
        Scribe_Values.Look(ref bleedingOut, "bleedingOut", true);
        Scribe_Values.Look(ref traderPresent, "traderPresent", true);
        Scribe_Values.Look(ref batteriesLow, "batteriesLow", true);
        Scribe_Values.Look(ref batteryLowPercent, "batteryLowPercent", DefaultBatteryLowPercent);
        Scribe_Values.Look(ref batteryLowHours, "batteryLowHours", DefaultBatteryLowHours);
        Scribe_Values.Look(ref invisibleCreatureAlert, "invisibleCreatureAlert", true);
        Scribe_Values.Look(ref hideLockedResearchBench, "hideLockedResearchBench", true);
        Scribe_Values.Look(ref hideLockedBatteries, "hideLockedBatteries", true);
        Scribe_Values.Look(ref gravshipReady, "gravshipReady", true);
        Scribe_Values.Look(ref invisibleCreatureLetter, "invisibleCreatureLetter", true);
        Scribe_Values.Look(ref permanentInjury, "permanentInjury", true);
        Scribe_Values.Look(ref injuryColonists, "injuryColonists", true);
        Scribe_Values.Look(ref injuryPrisoners, "injuryPrisoners", true);
        Scribe_Values.Look(ref injuryAnimals, "injuryAnimals", true);
        Scribe_Values.Look(ref injuryLostParts, "injuryLostParts", true);
        Scribe_Values.Look(ref injuryDuringSurgery, "injuryDuringSurgery", false);
        Scribe_Values.Look(ref injuryBrain, "injuryBrain", true);
        Scribe_Values.Look(ref injuryEyes, "injuryEyes", true);
        Scribe_Values.Look(ref injuryEars, "injuryEars", true);
        Scribe_Values.Look(ref injuryOrgans, "injuryOrgans", true);
        Scribe_Values.Look(ref injuryLimbs, "injuryLimbs", true);
        Scribe_Values.Look(ref injuryDigits, "injuryDigits", false);
        Scribe_Values.Look(ref injuryOther, "injuryOther", false);
        Scribe_Values.Look(ref surgerySucceeded, "surgerySucceeded", true);
        Scribe_Values.Look(ref wealthReadout, "wealthReadout", true);
    }

    public bool CountsPawn(Pawn pawn)
    {
        if (pawn.IsPrisonerOfColony)
        {
            return injuryPrisoners;
        }

        return pawn.RaceProps.Animal ? injuryAnimals : injuryColonists;
    }

    public bool Counts(InjuryPart part)
    {
        return part switch
        {
            InjuryPart.Brain => injuryBrain,
            InjuryPart.Eyes => injuryEyes,
            InjuryPart.Ears => injuryEars,
            InjuryPart.Organs => injuryOrgans,
            InjuryPart.Limbs => injuryLimbs,
            InjuryPart.Digits => injuryDigits,
            _ => injuryOther,
        };
    }
}
