using System;
using HarmonyLib;
using MoreNotifications;
using MoreNotifications.Hud;
using RimWorld;
using UIRethemed.Core;
using UIRethemed.Notifications;
using UnityEngine;
using Verse;

namespace MoreNotificationsUIRethemedNotifications
{
    // The colony wealth as the last row of UI Rethemed - Notifications' Events list, drawn like its days of food row.
    [StaticConstructorOnStartup]
    public static class WealthRow
    {
        private const int HoverSalt = 0x3D1E7A12;

        private static readonly Texture2D Icon = CoreWidgets.Icon("coins");

        // The map the row was last counted for this frame; null when it isn't shown.
        private static Map shownMap;
        private static bool failed;

        static WealthRow()
        {
            new Harmony("cruesoe.morenotifications.uirethemednotifications").PatchAll(typeof(WealthRow).Assembly);
            WealthReadout.DrawnElsewhere = () => !failed && Parts.ConditionsOn;
        }

        public static bool ShownNow => shownMap != null;

        public static string Label => WealthReadout.Label(shownMap);

        public static bool Shows(GameConditionManager manager)
        {
            Map map = manager == null ? null : manager.ownerMap ?? Find.AnyPlayerHomeMap;
            shownMap = !failed && MoreNotificationsMod.Settings.wealthReadout && map != null && map.IsPlayerHome && map.wealthWatcher != null ? map : null;
            return shownMap != null;
        }

        public static void Draw(GameConditionManager manager, float y)
        {
            if (!Shows(manager) || SectionHeading.Folded(HudSection.Events))
            {
                return;
            }

            Map map = shownMap;
            string label = WealthReadout.Label(map);
            float top = Mathf.Round(y) + ConditionRows.TotalHeight(manager) - StatusRow.Step;
            Rect row = StatusRow.RectIn(HudColumn.Shared, top, label);
            bool over = Mouse.IsOver(GizmoCover.Leave(row));
            float hover = ThemeMotion.Hover(row, HoverSalt, over);
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            NotificationStyle style = new NotificationStyle
            {
                color = NotificationStyles.ColorOf(NotificationKind.Neutral),
                icon = Icon,
                tintIcon = true,
            };
            StatusRow.Draw(row, style, label, hover, default, -1f, Placement.IconsLeft);
            if (over)
            {
                CoreWidgets.Tip(row, Keyed.Get("MoreNotifications_WealthReadout"), WealthReadout.Tip(map), null, style.color.Accent);
            }
        }

        public static void Fail(Exception ex)
        {
            if (failed)
            {
                return;
            }

            failed = true;
            shownMap = null;
            Log.Error("[More Notifications] The colony wealth row in UI Rethemed - Notifications failed, so it goes back above the date for this session: " + ex);
        }
    }
}
