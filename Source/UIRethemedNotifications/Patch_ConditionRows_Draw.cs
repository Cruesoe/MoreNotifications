using System;
using HarmonyLib;
using RimWorld;
using UIRethemed.Notifications;

namespace MoreNotificationsUIRethemedNotifications
{
    [HarmonyPatch(typeof(ConditionRows), nameof(ConditionRows.Draw))]
    public static class Patch_ConditionRows_Draw
    {
        // Draw moves y down as it lays out its rows, so the postfix takes the top from the prefix.
        public static void Prefix(float y, out float __state)
        {
            __state = y;
        }

        public static void Postfix(GameConditionManager manager, float __state)
        {
            try
            {
                WealthRow.Draw(manager, __state);
            }
            catch (Exception ex)
            {
                WealthRow.Fail(ex);
            }
        }
    }
}
