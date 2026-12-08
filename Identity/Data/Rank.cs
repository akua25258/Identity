using System;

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
}