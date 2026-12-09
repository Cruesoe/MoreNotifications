using System;
using HarmonyLib;
using RimWorld;
using UIRethemed.Notifications;

namespace MoreNotificationsUIRethemedNotifications
{
    [HarmonyPatch(typeof(ConditionRows), nameof(ConditionRows.TotalHeight))]
    public static class Patch_ConditionRows_TotalHeight
    {
        public static void Postfix(GameConditionManager manager, ref float __result)
        {
            try
            {
                if (WealthRow.Shows(manager) && !SectionHeading.Folded(HudSection.Events))
                {
                    __result += StatusRow.Step;
                }
            }
            catch (Exception ex)
            {
                WealthRow.Fail(ex);
            }
        }
    }
}
