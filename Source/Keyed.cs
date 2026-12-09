using System.Collections.Generic;
using Verse;

namespace MoreNotifications;

// Keyed strings without arguments, translated once per language.
public static class Keyed
{
    private static readonly Dictionary<string, string> Cache = new Dictionary<string, string>();
    private static readonly Dictionary<string, string> Tips = new Dictionary<string, string>();
    private static LoadedLanguage? language;

    public static string Get(string key)
    {
        EnsureLanguage();
        if (!Cache.TryGetValue(key, out string? text))
        {
            text = key.Translate();
            Cache[key] = text;
        }

        return text;
    }

    public static string Tip(string labelKey)
    {
        EnsureLanguage();
        if (!Tips.TryGetValue(labelKey, out string? text))
        {
            text = (labelKey + "Tip").Translate();
            Tips[labelKey] = text;
        }

        return text;
    }

    private static void EnsureLanguage()
    {
        if (language != LanguageDatabase.activeLanguage)
        {
            language = LanguageDatabase.activeLanguage;
            Cache.Clear();
            Tips.Clear();
        }
    }
}
