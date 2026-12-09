using HarmonyLib;
using RimWorld;
using Verse;

namespace MoreNotifications.Letters;

// Only operations that could have failed count as a success.
[HarmonyPatch(typeof(Recipe_Surgery), "CheckSurgeryFail")]
public static class Patch_Recipe_Surgery_CheckSurgeryFail
{
    public static void Postfix(Recipe_Surgery __instance, Pawn surgeon, Bill bill, bool __result)
    {
        if (!__result && surgeon != null && __instance.recipe.surgeryOutcomeEffect != null)
        {
            SurgeryLetter.MarkSucceeded(bill);
        }
    }
}
