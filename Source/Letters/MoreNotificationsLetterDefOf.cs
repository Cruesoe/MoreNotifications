using RimWorld;
using Verse;

namespace MoreNotifications.Letters;

[DefOf]
public static class MoreNotificationsLetterDefOf
{
    public static LetterDef MoreNotifications_PermanentInjury = null!;

    static MoreNotificationsLetterDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(MoreNotificationsLetterDefOf));
    }
}
