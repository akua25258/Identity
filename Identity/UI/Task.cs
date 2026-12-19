using System.Text;
using Identity.System;
using TMPro;

namespace Identity.UI;

public static class Task
{
    public static void Set(HudManager ins)
    {
        TMP_Text? taskText = ins.TaskPanel.GetComponentInChildren<TMP_Text>();
        if (taskText == null) return;
        string? text = Get();
        if (text != null && !taskText.ToString().Equals(text)) taskText.text = text;
    }
    
    private static string? Get()
    {
        var sb = new StringBuilder();

        if (GameManager.Instance.IsHideAndSeek()) {
            foreach (PlayerControl p in PlayerControl.AllPlayerControls)
            {
                if (p.Data == null) continue;
                
                var tasks = p.Data.Tasks;
                if (tasks.Count > 0)
                {
                    int comp = Main.GetTaskComp(p);
                    string color = comp == tasks.Count ? p.Data.IsDead ? "<color=#070>" : "<color=#0F0>" : comp > 0 && Rank(p) == 1 ? p.Data.IsDead ? "<color=#770>" : "<color=#FF0>" : p.Data.IsDead ? "<color=#777>" : "<color=#FFF>";
                    sb.AppendLine($"<size=85%>{color}・{Rank(p)}位 : {p.Data.PlayerName} ({p.Data.PlayerLevel}) : {comp}/{tasks.Count}</color></size>");
                }
            }
        } else {
            // if (Gm.Mode == 2) {
            //     byte? pairId = Pairs.GetPair(p.PlayerId);
            //     DataSystem? pairData = pairId != null ? Pd.GetData(pairId.Value) : null;
            //     sb.AppendLine(pairData != null ? $"<color=#0F0>ペア: {pairData.Name}</color>" : "<color=#AAA>ペア: なし</color>");
            // }
        }

        if (sb.Length == 0) return null;
        return sb.ToString();
    }

    private static int Rank(PlayerControl p1)
    {
        if (p1.Data == null) return -1;

        int task = Main.GetTaskComp(p1);
        int rank = 1;
        
        foreach (PlayerControl p2 in PlayerControl.AllPlayerControls)
        {
            if (p1 == p2 || p2.Data == null) continue;
            if (task < Main.GetTaskComp(p2)) rank++;
        }
        
        return rank;
    }
}