using System.Collections.Generic;

namespace Identity;

public static class Pd
{
    private static readonly HashSet<DataSystem> Data = new();

    public static void AddData(PlayerControl p)
    {
        if (GetData(p.PlayerId) == null) Data.Add(new DataSystem(p));
    }

    public static HashSet<DataSystem> GetAllData() { return Data;}

    public static DataSystem? GetData(byte id)
    {
        foreach (DataSystem d in Data) if (id == d.Pc.PlayerId) return d;
        return null;
    }
}

public class DataSystem(PlayerControl p)
{
    public PlayerControl Pc { get; set; } = p;
    public string Name { get; set; } = p.Data.PlayerName;
    public byte Team { get; set; } = byte.MinValue;
    public string? Role { get; set; } = string.Empty;
    
    public byte Status { get; set; } = 1; // 0: その他, 1: 生存, 2: 殺害 3: 追放, 4: 退室

    public int CanUseAbility { get; set; }
    public byte? TrackingPlayer { get; set; }
}