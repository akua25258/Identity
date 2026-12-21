using System.Collections.Generic;

namespace Identity.data;

public static class Pd
{
    private static readonly HashSet<DataSystem> Data = new();

    public static void AddData(PlayerControl p)
    {
        if (GetDataName(p.Data.PlayerName) == null) Data.Add(new DataSystem(p));
    }

    public static HashSet<DataSystem> GetAllData() { return Data; }

    public static DataSystem? GetData(byte id)
    {
        foreach (DataSystem d in Data) if (id == d.Pc.PlayerId) return d;
        return null;
    }

    public static DataSystem? GetDataName(string name)
    {
        foreach (DataSystem d in Data) if (name == d.Name) return d;
        return null;
    }
}

public class DataSystem(PlayerControl p)
{
    public readonly PlayerControl Pc = p;
    public readonly string Name = p.Data.PlayerName;
    public readonly string Color = p.Data.GetPlayerColorString();
    
    public byte Status = 1; // 0: その他, 1: 生存, 2: 殺害 3: 追放, 4: 退室
    public byte Team = byte.MinValue;
    public string Role = string.Empty;
    public int Task;
    public int MaxTask;
    
    public int Memo = -1;
    public int Point; // ミニゲームで使う予定

}