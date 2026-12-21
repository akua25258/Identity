namespace Identity.Other;

public static class Sabotage
{
    public static readonly SystemTypes[] GetTypes = [
        SystemTypes.Electrical,
        SystemTypes.LifeSupp,
        SystemTypes.Reactor,
        SystemTypes.Comms,
        SystemTypes.Doors,
        SystemTypes.HeliSabotage,
        SystemTypes.MushroomMixupSabotage
    ];

    public static readonly bool[] IsActive = new bool[GetTypes.Length];

    public static bool GetAmount(SystemTypes systemType, out byte amount)
    {
        amount = 0;
        switch (systemType)
        {
            case SystemTypes.Comms:
                amount = 0;
                return true;
            default:
                return false;
        }
    }
}