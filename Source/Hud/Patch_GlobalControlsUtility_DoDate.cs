using HarmonyLib;
using RimWorld;

namespace MoreNotifications.Hud;

[HarmonyPatch(typeof(GlobalControlsUtility), nameof(GlobalControlsUtility.DoDate))]
public static class Patch_GlobalControlsUtility_DoDate
{
    public static void Postfix(float leftX, float width, ref float curBaseY)
    {
        WealthReadout.NoteDateDrawn();
        if (!MoreNotificationsMod.Settings.wealthReadout || !WealthReadout.OnDateLine || WealthReadout.ShownMap == null)
        {
            return;
        }

        WealthReadout.DrawLine(leftX + width, curBaseY);
        curBaseY -= WealthReadout.RowHeight;
    }
}
