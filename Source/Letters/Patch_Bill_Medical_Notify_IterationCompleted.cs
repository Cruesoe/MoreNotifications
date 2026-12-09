using HarmonyLib;
using RimWorld;
using Verse;

namespace MoreNotifications.Letters;

[HarmonyPatch(typeof(Bill_Medical), nameof(Bill_Medical.Notify_IterationCompleted))]
public static class Patch_Bill_Medical_Notify_IterationCompleted
{
    public static void Prefix(Bill_Medical __instance, out Pawn? __state)
    {
        __state = __instance.billStack?.billGiver as Pawn;
        SurgeryLetter.Begin(__instance);
    }

    public static void Postfix(Bill_Medical __instance, Pawn billDoer, Pawn? __state)
    {
        SurgeryLetter.End(__instance, __state, billDoer);
    }
}
