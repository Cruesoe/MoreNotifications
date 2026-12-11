using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace MoreNotifications.Hud;

// The rect already includes the wealth row added in TotalHeightAt, at its top.
[HarmonyPatch(typeof(GameConditionManager), nameof(GameConditionManager.DoConditionsUI))]
public static class Patch_GameConditionManager_DoConditionsUI
{
    public static void Prefix(GameConditionManager __instance, ref Rect rect)
    {
        if (!WealthReadout.AboveConditions || !WealthReadout.IsTopConditions(__instance) || rect.height < WealthReadout.RowHeight)
        {
            return;
        }

        WealthReadout.DrawLine(rect.xMax, rect.y + WealthReadout.RowHeight);
        rect.yMin += WealthReadout.RowHeight;
    }
}
