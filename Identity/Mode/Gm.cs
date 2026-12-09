using System;
using System.Collections.Generic;
using System.Text;
using Identity.data;
using Identity.Data;
using Identity.System;

namespace Identity.Mode;

public static class Gm
{
    public static int Mode;
    public static float Time;
    
    private static readonly Random Rdm = new();
    public static HashSet<byte[]> Pairs = new();
    
    public static void SendModeMessage()
    {
        if (!AmongUsClient.Instance.AmHost) return;
        
        string text = Mode switch
        {
            1 => $"勝利に貢献してポイントを獲得しよう。\n\n【上位ランキング】{Rank.Ranking()}",
            2 => $"今回のペアはこちら...\n{Pair(false)}",
            _ => string.Empty
        };
        
        if (text != string.Empty) SendMessage.SendChat($"【{Mode}】\n" + text);
    }

    public static void Start()
    {
        Il2CppSystem.Collections.Generic.List<PlayerControl> pc = PlayerControl.AllPlayerControls;
        
        if (Mode == 2)
        {
            Pairs.Clear();
            
            List<byte> activeIds = new();
            for (int i = 0; i < pc.Count; i++)
            {
                PlayerControl p = pc[i];
                if (p != null && p.Data != null && !p.Data.Disconnected) activeIds.Add(p.PlayerId);
            }
            byte[] players = activeIds.ToArray();
            
            for (int i = players.Length - 1; i > 0; i--)
            {
                int j = Rdm.Next(i + 1);
                (players[i], players[j]) = (players[j], players[i]);
            }
            
            for (int i = 0; i < players.Length; i += 2)
            {
                if (i + 1 < players.Length) Pairs.Add(new[] { players[i], players[i + 1] });
                else Pairs.Add(new[] { players[i] });
            }
        }
    }

    public static string Pair(bool openRole) { return Pair(openRole, false); }
    public static string Pair(bool openRole, bool hideCrewmate)
    {
        StringBuilder sb = new();

        foreach (byte[] p in Pairs)
        {
            DataSystem? pd1 = Pd.GetData(p[0]);
            DataSystem? pd2 = Pd.GetData(p[1]);
            
            if (pd1 != null && pd2 != null && hideCrewmate && pd1.Role.Equals("クルー") && Pd.GetData(p[1]) != null && pd2.Role.Equals("クルー")) continue;
            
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
}