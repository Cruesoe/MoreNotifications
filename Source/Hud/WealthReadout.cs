using System;
using UnityEngine;
using Verse;

namespace MoreNotifications.Hud;

public static class WealthReadout
{
    // Set by an add-on that draws the readout in its own place; the date line then steps aside.
    public static Func<bool>? DrawnElsewhere;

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
