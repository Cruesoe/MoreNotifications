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

    private static LoadedLanguage? labelLanguage;
    private static int labelMapId = -1;
    private static int labelRounded = int.MinValue;
    private static string label = string.Empty;

    // Rebuilt at most once a second while hovered.
    private static int tipMapId = -1;
    private static float tipTime = -1f;
    private static string tip = string.Empty;

    public static void Postfix(float leftX, float width, ref float curBaseY)
    {
        if (!MoreNotificationsMod.Settings.wealthReadout || Event.current.type == EventType.Layout)
        {
            return;
        }

        Map? map = Find.CurrentMap ?? Find.AnyPlayerHomeMap;
        if (map?.wealthWatcher == null)
        {
            return;
        }

        float total = map.wealthWatcher.WealthTotal;
        int rounded = Mathf.RoundToInt(total);
        if (labelMapId != map.uniqueID || labelRounded != rounded || labelLanguage != LanguageDatabase.activeLanguage)
        {
            labelLanguage = LanguageDatabase.activeLanguage;
            labelMapId = map.uniqueID;
            labelRounded = rounded;
            label = "MoreNotifications_ColonyWealth".Translate(total.ToStringMoney());
        }

        Rect rect = new Rect(leftX, curBaseY - RowHeight, width - RightPad, RowHeight);
        Text.Font = GameFont.Small;
        Text.Anchor = TextAnchor.MiddleRight;
        Widgets.Label(rect, label);
        Text.Anchor = TextAnchor.UpperLeft;
        if (Mouse.IsOver(rect))
        {
            Widgets.DrawHighlight(rect);
            float now = Time.realtimeSinceStartup;
            if (tipMapId != map.uniqueID || now - tipTime >= 1f || now < tipTime)
            {
                tipMapId = map.uniqueID;
                tipTime = now;
                tip = WealthTooltip.Build(map);
            }

            TooltipHandler.TipRegion(rect, new TipSignal(tip, 0x3D1E7A11));
        }

        curBaseY -= RowHeight;
    }

    public static void Forget()
    {
        labelMapId = -1;
        tipMapId = -1;
        tip = string.Empty;
    }
}
