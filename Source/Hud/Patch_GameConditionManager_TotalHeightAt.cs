using HarmonyLib;
using RimWorld;

namespace MoreNotifications.Hud;

[HarmonyPatch(typeof(GameConditionManager), nameof(GameConditionManager.TotalHeightAt))]
public static class Patch_GameConditionManager_TotalHeightAt
{
    public static void Postfix(GameConditionManager __instance, ref float __result)
    {
        if (WealthReadout.AboveConditions && WealthReadout.IsTopConditions(__instance))
        {
            __result += WealthReadout.RowHeight;
        }
    }
}
