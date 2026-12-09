using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace MoreNotifications.Hud;

// The wealth line sits above the date, so it shows on the map and the world view, with any mod that redraws the date.
[HarmonyPatch(typeof(GlobalControlsUtility), nameof(GlobalControlsUtility.DoDate))]
public static class Patch_GlobalControlsUtility_DoDate
{
    private const float RowHeight = 26f;
    private const float RightPad = 7f;

    public static void Postfix(float leftX, float width, ref float curBaseY)
    {
        if (!MoreNotificationsMod.Settings.wealthReadout || Event.current.type == EventType.Layout || !WealthReadout.OnDateLine)
        {
            return;
        }

        Map? map = Find.CurrentMap ?? Find.AnyPlayerHomeMap;
        if (map?.wealthWatcher == null)
        {
            return;
        }

        Rect rect = new Rect(leftX, curBaseY - RowHeight, width - RightPad, RowHeight);
        Text.Font = GameFont.Small;
        Text.Anchor = TextAnchor.MiddleRight;
        Widgets.Label(rect, WealthReadout.Label(map));
        Text.Anchor = TextAnchor.UpperLeft;
        if (Mouse.IsOver(rect))
        {
            Widgets.DrawHighlight(rect);
            TooltipHandler.TipRegion(rect, new TipSignal(WealthReadout.Tip(map), 0x3D1E7A11));
        }

        curBaseY -= RowHeight;
    }
}
