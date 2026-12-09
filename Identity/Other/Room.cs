using UnityEngine;

namespace Identity.Other;

public static class Room
{
    public static bool InHallway(PlayerControl p)
    {
        if (p == null || p.Data == null) return false;
        BepInEx.Logging.Logger.CreateLogSource("Identity").LogInfo("" + ShipStatus.Instance.GetComponentsInChildren<SystemTypes>());
        if (ShipStatus.Instance == null) return false;

        Vector2 pos = p.GetTruePosition();

        return ShipStatus.Instance.GetComponentsInChildren<SystemTypes>() == null;
    }
}