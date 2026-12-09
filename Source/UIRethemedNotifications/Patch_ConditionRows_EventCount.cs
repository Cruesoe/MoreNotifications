using System;
using HarmonyLib;
using RimWorld;
using UIRethemed.Notifications;

namespace MoreNotificationsUIRethemedNotifications
{
    [HarmonyPatch(typeof(ConditionRows), nameof(ConditionRows.EventCount))]
    public static class Patch_ConditionRows_EventCount
    {
        public static void Postfix(GameConditionManager manager, ref int __result)
        {
            try
            {
                if (WealthRow.Shows(manager))
                {
                    __result++;
                }
            }
            catch (Exception ex)
            {
                WealthRow.Fail(ex);
            }
        }
    }
}
