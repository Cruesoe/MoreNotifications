using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MoreNotifications.Letters;

public static class InjuryParts
{
    public static InjuryPart Of(BodyPartRecord part, List<Hediff> hediffs)
    {
        List<BodyPartTagDef> tags = part.def.tags;
        if (tags.Contains(BodyPartTagDefOf.ConsciousnessSource))
        {
            return InjuryPart.Brain;
        }

        if (tags.Contains(BodyPartTagDefOf.SightSource))
        {
            return InjuryPart.Eyes;
        }

        if (tags.Contains(BodyPartTagDefOf.HearingSource))
        {
            return InjuryPart.Ears;
        }

        if (tags.Contains(BodyPartTagDefOf.ManipulationLimbDigit) || tags.Contains(BodyPartTagDefOf.MovingLimbDigit))
        {
            return InjuryPart.Digits;
        }

        if (tags.Contains(BodyPartTagDefOf.ManipulationLimbCore) || tags.Contains(BodyPartTagDefOf.ManipulationLimbSegment)
            || tags.Contains(BodyPartTagDefOf.MovingLimbCore) || tags.Contains(BodyPartTagDefOf.MovingLimbSegment))
        {
            return InjuryPart.Limbs;
        }

        // Bones such as the skull and ribs are inside too, but solid.
        return part.depth == BodyPartDepth.Inside && !part.def.IsSolid(part, hediffs) ? InjuryPart.Organs : InjuryPart.Other;
    }
}
