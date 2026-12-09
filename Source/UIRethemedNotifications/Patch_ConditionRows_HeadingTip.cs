using System;
using HarmonyLib;
using UIRethemed.Notifications;

namespace MoreNotificationsUIRethemedNotifications
{
    [HarmonyPatch(typeof(ConditionRows), nameof(ConditionRows.HeadingTip))]
    public static class Patch_ConditionRows_HeadingTip
    {
        public static void Postfix(ref string __result)
        {
            try
            {
                if (WealthRow.ShownNow)
                {
                    __result += (__result.Length > 0 ? "\n- " : "- ") + WealthRow.Label;
                }
            }
            catch (Exception ex)
            {
                WealthRow.Fail(ex);
            }
        }
    }
}
