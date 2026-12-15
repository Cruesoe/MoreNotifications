using System;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace MoreNotifications.Hud;

public static class WealthReadout
{
    // Set by an add-on that draws the readout in its own place; the date line then steps aside.
    public static Func<bool>? DrawnElsewhere;

    // Vanilla UI+ draws its own wealth line in its HUD, so this one stays off while it is active.
    public static readonly bool TakenByVanillaUiPlus = ModsConfig.IsActive("cruesoe.vanillauiplus");

    public static bool Enabled => MoreNotificationsMod.Settings.wealthReadout && !TakenByVanillaUiPlus;

    public const float RowHeight = 26f;
    private const float RightPad = 7f;
    private const float LineWidth = 200f;

    private static int dateFrame = -10;
    private static LoadedLanguage? labelLanguage;

    private static int labelMapId = -1;
    private static int labelRounded = int.MinValue;
    private static string label = string.Empty;

    // Rebuilt at most once a second while hovered.
    private static int tipMapId = -1;
    private static float tipTime = -1f;
    private static string tip = string.Empty;

    public static bool OnDateLine
    {
        get
        {
            if (DrawnElsewhere == null)
            {
                return true;
            }

            try
            {
                return !DrawnElsewhere();
            }
            catch (Exception ex)
            {
                DrawnElsewhere = null;
                Log.Error("[More Notifications] Couldn't tell where the colony wealth is drawn, so it goes back above the date for this session: " + ex);
                return true;
            }
        }
    }

    // Above the conditions list when no date line was drawn, as when a HUD mod shows the date elsewhere.
    public static bool AboveConditions => Enabled && dateFrame < Time.frameCount - 1 && OnDateLine && ShownMap != null;

    public static Map? ShownMap
    {
        get
        {
            Map? current = Find.CurrentMap;
            return current != null && current.IsPlayerHome && current.wealthWatcher != null ? current : Find.AnyPlayerHomeMap;
        }
    }

    public static bool IsTopConditions(GameConditionManager manager) =>
        WorldRendererUtility.WorldSelected ? manager == Find.World?.gameConditionManager : manager.ownerMap != null && manager.ownerMap == Find.CurrentMap;

    public static void NoteDateDrawn() => dateFrame = Time.frameCount;

    public static void DrawLine(float right, float bottom)
    {
        Map? map = ShownMap;
        if (map?.wealthWatcher == null)
        {
            return;
        }

        Rect rect = new Rect(right - LineWidth, bottom - RowHeight, LineWidth - RightPad, RowHeight);
        Text.Font = GameFont.Small;
        Text.Anchor = TextAnchor.MiddleRight;
        Widgets.Label(rect, Label(map));
        Text.Anchor = TextAnchor.UpperLeft;
        if (Mouse.IsOver(rect))
        {
            Widgets.DrawHighlight(rect);
            TooltipHandler.TipRegion(rect, new TipSignal(Tip(map), 0x3D1E7A11));
        }
    }

    public static string Label(Map map)
    {
        float total = map.wealthWatcher.WealthTotal;
        int rounded = Mathf.RoundToInt(total);
        if (labelMapId != map.uniqueID || labelRounded != rounded || labelLanguage != LanguageDatabase.activeLanguage)
        {
            labelLanguage = LanguageDatabase.activeLanguage;
            labelMapId = map.uniqueID;
            labelRounded = rounded;
            label = "MoreNotifications_ColonyWealth".Translate(total.ToStringMoney());
        }

        return label;
    }

    public static string Tip(Map map)
    {
        float now = Time.realtimeSinceStartup;
        if (tipMapId != map.uniqueID || now - tipTime >= 1f || now < tipTime)
        {
            tipMapId = map.uniqueID;
            tipTime = now;
            tip = WealthTooltip.Build(map);
        }

        return tip;
    }

    public static void Forget()
    {
        labelMapId = -1;
        tipMapId = -1;
        tip = string.Empty;
    }
}
