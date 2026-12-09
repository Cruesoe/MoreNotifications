using System;
using HarmonyLib;
using UIRethemed.Notifications;
using UnityEngine;

namespace MoreNotificationsUIRethemedNotifications
{
    // Widens the Events column to fit the wealth row.
    [HarmonyPatch(typeof(HudColumn), nameof(HudColumn.Width))]
    public static class Patch_HudColumn_Width
    {
        public static void Prefix(HudSection section, ref float width)
        {
            try
            {
                if (section == HudSection.Events && WealthRow.ShownNow)
                {
                    width = Mathf.Max(width, StatusRow.WidthFor(WealthRow.Label));
                }
            }
            catch (Exception ex)
            {
                WealthRow.Fail(ex);
            }
        }
    }
}
