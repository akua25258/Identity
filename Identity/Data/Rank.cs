using System;
using System.Text;
using Il2CppSystem.Collections.Generic;

namespace Identity.Data;

public static class Rank
{
    public static int PlusPoint;
    public static int MinusPoint;
    public static string Score = String.Empty;

    public static int GetRank(PlayerControl p1)
    {
        int rank = 1;
        var json = Json.Load();
        var d1 = json[p1.Puid];
        foreach (string p2 in Json.Puid())
        {
            var d2 = json[p2];
            if (int.Parse(d1.Point) < int.Parse(d2.Point)) rank++;
        }
        return rank;
    }

    public static string Ranking()
    {
        List<PlayerControl> pc = PlayerControl.AllPlayerControls;
        StringBuilder sb = new();

        int[] point = new int[pc.Count];
        int[] rank = new int[pc.Count];
        foreach (PlayerControl pc1 in pc)
            if (Json.Load().TryGetValue(pc1.Puid, out var d)) point[pc1.PlayerId] = int.Parse(d.Point);
            else point[pc1.PlayerId] = -1;

        foreach (PlayerControl pc1 in pc) foreach (PlayerControl pc2 in pc)
            if (point[pc1.PlayerId] < point[pc2.PlayerId]) rank[pc1.PlayerId]++;

        byte rankingPlayer = 0;
        for (byte i = 0; i < pc.Count; i++)
        {
            foreach (PlayerControl pc3 in pc)
            {
                if (i != rank[pc3.PlayerId]) continue;
                sb.Append("\n").Append(i + 1).Append("位 | ").Append(pc3.name);
                rankingPlayer++;
            }
            
            if (rankingPlayer >= 3) break;
        }
        
        return sb.ToString();
    }
}