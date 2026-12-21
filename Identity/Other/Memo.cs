using Identity.data;
using UnityEngine;

namespace Identity.Other;

public static class Memo
{
    public static byte? Select;

    private static readonly string[] Role = [
        "確白クルー",
        "科学者",
        "エンジニア",
        "ノイズメーカー",
        "トラッカー",
        "探偵",
        "ジャッジ"
    ];

    public static void Update()
    {
        if (Select == null) return;
        byte ow = PlayerControl.LocalPlayer.PlayerId;
        DataSystem? owd = Pd.GetData(ow);
        DataSystem? d = Pd.GetData(Select.Value);
        if (d == null || owd is not { Status: 1 } || d.Pc.PlayerId == ow) return;
        bool left = Input.GetKeyDown(KeyCode.A);
        bool right = Input.GetKeyDown(KeyCode.D);
        
        if (left) {
            d.Memo--;
            if (d.Memo < -3) d.Memo = Role.Length - 1;
        } else if (right) {
            d.Memo++;
            if (d.Memo < -3 || d.Memo >= Role.Length) d.Memo = -3;
        }
    }

    public static string RoleMemo(byte id)
    {
        byte ow = PlayerControl.LocalPlayer.PlayerId;
        DataSystem? d = Pd.GetData(id);
        if (d == null || id == ow) return string.Empty;
        int r = d.Memo;

        if (r == -3) return "インポスター";
        if (r == -2) return "怪しい";
        if (r < 0) return string.Empty;
        return Role[r];
    }
}