using System;
using HarmonyLib;
using RimWorld;
using UIRethemed.Notifications;

namespace MoreNotificationsUIRethemedNotifications
{
    [HarmonyPatch(typeof(ConditionRows), nameof(ConditionRows.Draw))]
    public static class Patch_ConditionRows_Draw
    {
        public static void Postfix(GameConditionManager manager, float y)
        {
            try
            {
                WealthRow.Draw(manager, y);
            }
            catch (Exception ex)
            {
                WealthRow.Fail(ex);
            }
        }
    }
}
