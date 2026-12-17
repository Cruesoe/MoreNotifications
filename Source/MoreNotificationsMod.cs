using System;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace MoreNotifications;

public class MoreNotificationsMod : Mod
{
    private const float Indent = 24f;
    private const float SliderRowHeight = 30f;
    private const float SliderLabelFraction = 0.5f;
    private const float SubGroupGap = 8f;

    public static MoreNotificationsSettings Settings = null!;
    public static MoreNotificationsMod Instance = null!;

    // Set by the UI Rethemed add-on, which draws the page with Core's settings cards.
    public static Action<Rect>? CoreSettingsDrawer;

    // Slider labels, rebuilt only when their value or the language changes.
    private static int percentLabelValue = -1;
    private static int hoursLabelValue = -1;
    private static string percentLabel = string.Empty;
    private static string hoursLabel = string.Empty;
    private static LoadedLanguage? labelLanguage;

    public MoreNotificationsMod(ModContentPack content) : base(content)
    {
        Instance = this;
        Settings = GetSettings<MoreNotificationsSettings>();
        new Harmony(content.PackageId).PatchAll(typeof(MoreNotificationsMod).Assembly);
    }

    public override string SettingsCategory() => "More Notifications";

    public override void DoSettingsWindowContents(Rect inRect)
    {
        if (CoreSettingsDrawer != null)
        {
            try
            {
                CoreSettingsDrawer(inRect);
                return;
            }
            catch (Exception ex)
            {
                CoreSettingsDrawer = null;
                Log.Error("[More Notifications] The UI Rethemed settings page failed and the vanilla page is used for this session: " + ex);
            }
        }

        Listing_Standard list = new Listing_Standard { ColumnWidth = (inRect.width - Listing.ColumnSpacing) / 2f };
        list.Begin(inRect);

        Header(list, "MoreNotifications_SectionAlerts");
        Checkbox(list, 0f, "MoreNotifications_HostilesPresent", ref Settings.hostilesPresent, null);
        Checkbox(list, 0f, "MoreNotifications_BleedingOut", ref Settings.bleedingOut, null);
        Checkbox(list, 0f, "MoreNotifications_TraderPresent", ref Settings.traderPresent, null);
        Checkbox(list, 0f, "MoreNotifications_BatteriesLow", ref Settings.batteriesLow, null);
        string? batteriesOff = Settings.batteriesLow ? null : Keyed.Get("MoreNotifications_NeedsBatteriesLow");
        RefreshSliderLabels();
        Settings.batteryLowPercent = Slider(list, percentLabel, Settings.batteryLowPercent, 1f, 99f, "MoreNotifications_BatteryLowPercentTip", batteriesOff);
        Settings.batteryLowHours = Slider(list, hoursLabel, Settings.batteryLowHours, 1f, 24f, "MoreNotifications_BatteryLowHoursTip", batteriesOff);
        Checkbox(list, 0f, "MoreNotifications_InvisibleCreatureAlert", ref Settings.invisibleCreatureAlert, ModsConfig.AnomalyActive ? null : Keyed.Get("MoreNotifications_NeedsAnomaly"));
        Checkbox(list, 0f, "MoreNotifications_HideLockedResearchBench", ref Settings.hideLockedResearchBench, null);
        Checkbox(list, 0f, "MoreNotifications_HideLockedBatteries", ref Settings.hideLockedBatteries, null);

        list.Gap();
        Header(list, "MoreNotifications_SectionHud");
        Checkbox(list, 0f, "MoreNotifications_WealthReadout", ref Settings.wealthReadout, Hud.WealthReadout.TakenByVanillaUiPlus ? Keyed.Get("MoreNotifications_WealthByVanillaUiPlus") : null);

        list.NewColumn();
        Header(list, "MoreNotifications_SectionLetters");
        Checkbox(list, 0f, "MoreNotifications_GravshipReady", ref Settings.gravshipReady, ModsConfig.OdysseyActive ? null : Keyed.Get("MoreNotifications_NeedsOdyssey"));
        Checkbox(list, 0f, "MoreNotifications_InvisibleCreatureLetter", ref Settings.invisibleCreatureLetter, ModsConfig.AnomalyActive ? null : Keyed.Get("MoreNotifications_NeedsAnomaly"));
        Checkbox(list, 0f, "MoreNotifications_PermanentInjury", ref Settings.permanentInjury, null);
        string? injuryOff = Settings.permanentInjury ? null : Keyed.Get("MoreNotifications_NeedsPermanentInjury");
        Checkbox(list, Indent, "MoreNotifications_InjuryColonists", ref Settings.injuryColonists, injuryOff);
        Checkbox(list, Indent, "MoreNotifications_InjuryPrisoners", ref Settings.injuryPrisoners, injuryOff);
        Checkbox(list, Indent, "MoreNotifications_InjuryAnimals", ref Settings.injuryAnimals, injuryOff);
        Checkbox(list, Indent, "MoreNotifications_InjuryLostParts", ref Settings.injuryLostParts, injuryOff);
        Checkbox(list, Indent, "MoreNotifications_InjuryDuringSurgery", ref Settings.injuryDuringSurgery, injuryOff);
        list.Gap(SubGroupGap);
        Checkbox(list, Indent, "MoreNotifications_InjuryBrain", ref Settings.injuryBrain, injuryOff);
        Checkbox(list, Indent, "MoreNotifications_InjuryEyes", ref Settings.injuryEyes, injuryOff);
        Checkbox(list, Indent, "MoreNotifications_InjuryEars", ref Settings.injuryEars, injuryOff);
        Checkbox(list, Indent, "MoreNotifications_InjuryOrgans", ref Settings.injuryOrgans, injuryOff);
        Checkbox(list, Indent, "MoreNotifications_InjuryLimbs", ref Settings.injuryLimbs, injuryOff);
        Checkbox(list, Indent, "MoreNotifications_InjuryDigits", ref Settings.injuryDigits, injuryOff);
        Checkbox(list, Indent, "MoreNotifications_InjuryOther", ref Settings.injuryOther, injuryOff);
        Checkbox(list, 0f, "MoreNotifications_SurgerySucceeded", ref Settings.surgerySucceeded, null);

        list.End();
    }

    private static void Header(Listing_Standard list, string key)
    {
        Text.Font = GameFont.Medium;
        list.Label(Keyed.Get(key));
        Text.Font = GameFont.Small;
    }

    private static void Checkbox(Listing_Standard list, float indent, string key, ref bool value, string? disabledReason)
    {
        Rect row = list.GetRect(Text.LineHeight);
        list.Gap(list.verticalSpacing);
        row.xMin += indent;
        bool disabled = disabledReason != null;
        Widgets.CheckboxLabeled(row, Keyed.Get(key), ref value, disabled);
        if (Mouse.IsOver(row))
        {
            Widgets.DrawHighlight(row);
        }

        TooltipHandler.TipRegion(row, disabledReason ?? Keyed.Tip(key));
    }

    private static float Slider(Listing_Standard list, string label, float value, float min, float max, string tipKey, string? disabledReason)
    {
        Rect row = list.GetRect(SliderRowHeight);
        list.Gap(list.verticalSpacing);
        row.xMin += Indent;
        bool disabled = disabledReason != null;
        GUI.color = disabled ? Widgets.InactiveColor : Color.white;
        Text.Anchor = TextAnchor.MiddleLeft;
        Widgets.Label(row.LeftPart(SliderLabelFraction), label);
        Text.Anchor = TextAnchor.UpperLeft;
        float result = Widgets.HorizontalSlider(row.RightPart(1f - SliderLabelFraction), value, min, max, middleAlignment: true, roundTo: 1f);
        GUI.color = Color.white;
        TooltipHandler.TipRegion(row, disabledReason ?? Keyed.Get(tipKey));
        return disabled ? value : result;
    }

    private static void RefreshSliderLabels()
    {
        int percent = Mathf.RoundToInt(Settings.batteryLowPercent);
        int hours = Mathf.RoundToInt(Settings.batteryLowHours);
        if (labelLanguage != LanguageDatabase.activeLanguage || percent != percentLabelValue || hours != hoursLabelValue)
        {
            labelLanguage = LanguageDatabase.activeLanguage;
            percentLabelValue = percent;
            hoursLabelValue = hours;
            percentLabel = "MoreNotifications_BatteryLowPercent".Translate(percent);
            hoursLabel = "MoreNotifications_BatteryLowHours".Translate(hours);
        }
    }
}
