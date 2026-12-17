using System;
using System.Collections.Generic;
using MoreNotifications;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace MoreNotificationsUIRethemed
{
    [StaticConstructorOnStartup]
    public static class CoreSettingsPage
    {
        private const string AlertsKey = "Alerts";
        private const string ReadoutsKey = "Readouts";
        private const string LettersKey = "Letters";
        private const string InjuryKey = "Injury";
        private const float Gap = 12f;
        private const float CardGap = 8f;

        private static readonly Texture2D AlertsTex = CoreWidgets.Icon("bell");
        private static readonly Texture2D ReadoutsTex = CoreWidgets.Icon("coins");
        private static readonly Texture2D LettersTex = CoreWidgets.Icon("envelope-simple");
        private static readonly Texture2D InjuryTex = CoreWidgets.Icon("bandaids");

        // Every card starts open; a player's collapse lasts for the session.
        private static readonly HashSet<string> open = new HashSet<string> { AlertsKey, ReadoutsKey, LettersKey, InjuryKey };
        private static readonly SettingsCards cards = new SettingsCards("MoreNotifications", () => open);
        private static readonly Func<float, float, float> leftCards = LeftCards;
        private static readonly Func<float, float, float> rightCards = RightCards;
        private static readonly Action<Listing_Standard> alertsCard = AlertsCard;
        private static readonly Action<Listing_Standard> readoutsCard = ReadoutsCard;
        private static readonly Action<Listing_Standard> lettersCard = LettersCard;
        private static readonly Action<Listing_Standard> injuryCard = InjuryCard;
        private static readonly Func<float, string> percentText = PercentText;
        private static readonly Func<float, string> hoursText = HoursText;
        private static readonly Action<float> setPercent = v => Settings.batteryLowPercent = v;
        private static readonly Action<float> setHours = v => Settings.batteryLowHours = v;

        // Slider labels, made once each; the hour labels again when the language changes.
        private static readonly string[] percents = new string[100];
        private static readonly string[] hours = new string[25];
        private static LoadedLanguage valueLanguage;

        private static Vector2 leftScroll;
        private static float leftHeight;
        private static Vector2 rightScroll;
        private static float rightHeight;

        private static MoreNotificationsSettings Settings => MoreNotificationsMod.Settings;

        static CoreSettingsPage()
        {
            MoreNotificationsMod.CoreSettingsDrawer = Draw;
            SettingsWindow.UseTheme(MoreNotificationsMod.Instance);
        }

        private static string T(string key) => Keyed.Get(key);

        private static void Draw(Rect rect)
        {
            float half = Mathf.Floor((rect.width - Gap) / 2f);
            try
            {
                leftHeight = cards.Column(new Rect(rect.x, rect.y, half, rect.height), ref leftScroll, leftHeight, leftCards);
                rightHeight = cards.Column(new Rect(rect.xMax - half, rect.y, half, rect.height), ref rightScroll, rightHeight, rightCards);
            }
            finally
            {
                Theme.CloseScrolls();
                Theme.Reset();
            }

            cards.Finish();
        }

        private static float LeftCards(float y, float width)
        {
            y = cards.Card(y, width, AlertsKey, AlertsTex, T("MoreNotifications_SectionAlerts"), "", alertsCard);
            return cards.Card(y + CardGap, width, ReadoutsKey, ReadoutsTex, T("MoreNotifications_SectionHud"), "", readoutsCard);
        }

        private static float RightCards(float y, float width)
        {
            y = cards.Card(y, width, LettersKey, LettersTex, T("MoreNotifications_SectionLetters"), "", lettersCard);
            return cards.Card(y + CardGap, width, InjuryKey, InjuryTex, T("MoreNotifications_PermanentInjury"), "", injuryCard);
        }

        private static void Tick(Listing_Standard listing, string key, ref bool value, string disabledKey = null)
        {
            bool enabled = disabledKey == null;
            SettingsCards.Tick(listing, null, Theme.TextDim, T(key), ref value, enabled ? Keyed.Tip(key) : T(disabledKey), enabled);
        }

        private static void SubTick(Listing_Standard listing, ref float rail, string key, ref bool value, string disabledKey)
        {
            bool enabled = disabledKey == null;
            SettingsCards.SubTick(listing, ref rail, null, Theme.TextDim, T(key), ref value, enabled ? Keyed.Tip(key) : T(disabledKey), enabled);
        }

        private static void AlertsCard(Listing_Standard listing)
        {
            listing.ColumnWidth -= 2f;
            MoreNotificationsSettings settings = Settings;
            Tick(listing, "MoreNotifications_HostilesPresent", ref settings.hostilesPresent);
            Tick(listing, "MoreNotifications_BleedingOut", ref settings.bleedingOut);
            Tick(listing, "MoreNotifications_TraderPresent", ref settings.traderPresent);
            Tick(listing, "MoreNotifications_BatteriesLow", ref settings.batteriesLow);
            if (settings.batteriesLow)
            {
                cards.Slider(listing, T("MoreNotifications_BatteryLowChargeName"), T("MoreNotifications_BatteryLowPercentTip"), settings.batteryLowPercent, 1f, 99f, 1f, percentText, MoreNotificationsSettings.DefaultBatteryLowPercent, setPercent);
                cards.Slider(listing, T("MoreNotifications_BatteryLowTimeName"), T("MoreNotifications_BatteryLowHoursTip"), settings.batteryLowHours, 1f, 24f, 1f, hoursText, MoreNotificationsSettings.DefaultBatteryLowHours, setHours);
            }
            else
            {
                string needs = T("MoreNotifications_NeedsBatteriesLow");
                SettingsCards.Readout(listing, T("MoreNotifications_BatteryLowChargeName"), needs, needs, percentText(settings.batteryLowPercent));
                SettingsCards.Readout(listing, T("MoreNotifications_BatteryLowTimeName"), needs, needs, hoursText(settings.batteryLowHours));
            }

            Tick(listing, "MoreNotifications_InvisibleCreatureAlert", ref settings.invisibleCreatureAlert, ModsConfig.AnomalyActive ? null : "MoreNotifications_NeedsAnomaly");
            Tick(listing, "MoreNotifications_HideLockedResearchBench", ref settings.hideLockedResearchBench);
            Tick(listing, "MoreNotifications_HideLockedBatteries", ref settings.hideLockedBatteries);
        }

        private static void ReadoutsCard(Listing_Standard listing)
        {
            listing.ColumnWidth -= 2f;
            Tick(listing, "MoreNotifications_WealthReadout", ref Settings.wealthReadout, MoreNotifications.Hud.WealthReadout.TakenByVanillaUiPlus ? "MoreNotifications_WealthByVanillaUiPlus" : null);
        }

        private static void LettersCard(Listing_Standard listing)
        {
            listing.ColumnWidth -= 2f;
            MoreNotificationsSettings settings = Settings;
            Tick(listing, "MoreNotifications_GravshipReady", ref settings.gravshipReady, ModsConfig.OdysseyActive ? null : "MoreNotifications_NeedsOdyssey");
            Tick(listing, "MoreNotifications_InvisibleCreatureLetter", ref settings.invisibleCreatureLetter, ModsConfig.AnomalyActive ? null : "MoreNotifications_NeedsAnomaly");
            Tick(listing, "MoreNotifications_SurgerySucceeded", ref settings.surgerySucceeded);
        }

        private static void InjuryCard(Listing_Standard listing)
        {
            listing.ColumnWidth -= 2f;
            MoreNotificationsSettings settings = Settings;
            Tick(listing, "MoreNotifications_PermanentInjury", ref settings.permanentInjury);
            string off = settings.permanentInjury ? null : "MoreNotifications_NeedsPermanentInjury";
            float rail = SettingsCards.SubTickRail(listing);
            SubTick(listing, ref rail, "MoreNotifications_InjuryColonists", ref settings.injuryColonists, off);
            SubTick(listing, ref rail, "MoreNotifications_InjuryPrisoners", ref settings.injuryPrisoners, off);
            SubTick(listing, ref rail, "MoreNotifications_InjuryAnimals", ref settings.injuryAnimals, off);
            SubTick(listing, ref rail, "MoreNotifications_InjuryLostParts", ref settings.injuryLostParts, off);
            SubTick(listing, ref rail, "MoreNotifications_InjuryDuringSurgery", ref settings.injuryDuringSurgery, off);

            SettingsCards.Subheading(listing, T("MoreNotifications_InjuryBodyParts"));
            Tick(listing, "MoreNotifications_InjuryBrain", ref settings.injuryBrain, off);
            Tick(listing, "MoreNotifications_InjuryEyes", ref settings.injuryEyes, off);
            Tick(listing, "MoreNotifications_InjuryEars", ref settings.injuryEars, off);
            Tick(listing, "MoreNotifications_InjuryOrgans", ref settings.injuryOrgans, off);
            Tick(listing, "MoreNotifications_InjuryLimbs", ref settings.injuryLimbs, off);
            Tick(listing, "MoreNotifications_InjuryDigits", ref settings.injuryDigits, off);
            Tick(listing, "MoreNotifications_InjuryOther", ref settings.injuryOther, off);
        }

        private static string PercentText(float value)
        {
            int shown = Mathf.Clamp(Mathf.RoundToInt(value), 0, percents.Length - 1);
            return percents[shown] ??= shown + "%";
        }

        private static string HoursText(float value)
        {
            if (valueLanguage != LanguageDatabase.activeLanguage)
            {
                valueLanguage = LanguageDatabase.activeLanguage;
                Array.Clear(hours, 0, hours.Length);
            }

            int shown = Mathf.Clamp(Mathf.RoundToInt(value), 0, hours.Length - 1);
            return hours[shown] ??= "MoreNotifications_HoursValue".Translate(shown);
        }
    }
}
