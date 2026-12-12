using System.Collections.Generic;
using System.Text;
using AmongUs.GameOptions;
using Identity.data;

namespace Identity.Mode;

public static class Pairs
{
    public static HashSet<byte[]> Pair = new();
    public static int BreakHeart;

    public static string PairList(bool openRole, bool hideCrewmate = false)
    {
        StringBuilder sb = new();

        foreach (byte[] p in Pair)
        {
            DataSystem? pd1 = Pd.GetData(p[0]);
            DataSystem? pd2 = p.Length > 1 ? Pd.GetData(p[1]) : null;
            
            // if (pd1 == null || pd2 == null) continue;
            if (hideCrewmate && !(pd1 == null || pd2 == null || pd1.Team == 1 && pd2.Team == 1)) continue;
            
            string name1 = pd1?.Pc.Data.GetPlayerColorString() ?? "なし";
            string role1 = openRole ? pd1?.Role ?? string.Empty : string.Empty;
            if (!string.IsNullOrEmpty(role1)) role1 = "(" + role1 + ")";
            string name2 = p.Length > 1 ? pd2?.Pc.Data.GetPlayerColorString() ?? "なし" : "なし";
            string role2 = openRole ? pd2?.Role ?? string.Empty : string.Empty;
            if (!string.IsNullOrEmpty(role2)) role2 = "(" + role2 + ")";
            sb.Append("\n").Append(name1).Append(role1).Append(" & ").Append(name2).Append(role2);
        }
        
        return sb.ToString();
    }

    public static byte? GetPair(byte p)
    {
        foreach (byte[] pair in Pair)
        {
            if (pair[0] == p) return pair.Length > 1 ? pair[1] : null;
            if (pair.Length > 1 && pair[1] == p) return pair[0];
        }
        return null;
    }

    public static void PairDebuff(byte p)
    {
        if (AmongUsClient.Instance?.AmHost != true || ShipStatus.Instance == null || Gm.Mode != 2) return;

        byte? pair = GetPair(p);
        if (pair != null)
        {
            DataSystem? d = Pd.GetData(pair.Value);
            if (d is not { Status: 1 }) return;
            BreakHeart++;
        }
        
        IGameOptions? opt = GameOptionsManager.Instance?.CurrentGameOptions;
        if (opt == null) return;

        opt.SetFloat(FloatOptionNames.PlayerSpeedMod, Gm.BaseSpeed + PairDebuffPercent());
        opt.SetFloat(FloatOptionNames.ImpostorLightMod, Gm.BaseCrewVision - PairDebuffPercent());
        opt.SetFloat(FloatOptionNames.CrewLightMod, Gm.BaseImpVision + PairDebuffPercent());
        
        LogicOptions? logicOptions = GameManager.Instance?.LogicOptions;
        logicOptions?.SyncOptions();
    }

    private static float PairDebuffPercent() { return BreakHeart * 0.2f; }
}