using Verse;

namespace MoreNotifications.Alerts;

public static class PlayerMaps
{
    // A player home, or any map with a free colonist on it.
    public static bool HasPresence(Map map)
    {
        return map.IsPlayerHome || map.mapPawns.FreeColonistsSpawnedCount > 0;
    }
}
