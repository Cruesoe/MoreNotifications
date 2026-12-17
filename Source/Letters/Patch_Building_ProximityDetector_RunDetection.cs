using HarmonyLib;
using RimWorld;

namespace MoreNotifications.Letters;

[HarmonyPatch(typeof(Building_ProximityDetector), "RunDetection")]
public static class Patch_Building_ProximityDetector_RunDetection
{
    public static void Prefix(Building_ProximityDetector __instance, out bool __state)
    {
        __state = __instance.ShouldBeLitNow();
    }

    public static void Postfix(Building_ProximityDetector __instance, bool __state)
    {
        if (!__state && __instance.ShouldBeLitNow())
        {
            InvisibleCreatureLetter.Triggered(__instance);
        }
    }
}
