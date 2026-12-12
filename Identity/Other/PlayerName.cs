using AmongUs.GameOptions;
using Identity.data;
using Identity.Mode;
using Identity.System;
using TMPro;

namespace Identity.Other;

public static class PlayerName
{
    public static void SetTaskTurn(PlayerControl p)
    {
        TextMeshPro? text = p.cosmetics?.nameText;
        if (text == null) return;
        
        text.text = GetText(p, text);
    }
    
    public static void SetMeetingTurn(PlayerVoteArea a)
    {
        DataSystem? d = Pd.GetData(a.PlayerId.Value);
        if (d == null) return;
        TextMeshPro? text = a.NameText;
        if (text == null) return;
        
        text.text = GetText(d.Pc, text);
    }

    private static string GetText(PlayerControl p, TextMeshPro text)
    {
        bool isHaS = GameManager.Instance != null && GameManager.Instance.IsHideAndSeek();
        DataSystem? pd1 = Pd.GetDataName(PlayerControl.LocalPlayer.Data.PlayerName);
        DataSystem? pd2 = Pd.GetDataName(p.Data.PlayerName);
        
        bool dataOpen = pd1 != null && pd1.Status != 1 
                        || pd1 == pd2
                        || isHaS && PlayerControl.LocalPlayer.Data.Role.Role != RoleTypes.Impostor;

        if (isHaS && dataOpen)
        {
            if (!text.gameObject.activeSelf) text.gameObject.SetActive(true);
            if (!text.enabled) text.enabled = true;
        }
        
        string? status = null;

        if (ShipStatus.Instance != null) {
            if (pd1 != null) status = GetRole(p, dataOpen, true);
            else if (pd2 != null) status = GetRole(p, true);
        } else {
            if (pd2 != null) status = GetRole(p, true);
            else status = "<size=2>" + (p.OwnerId == AmongUsClient.Instance.HostId ? "<color=#FF0>★ホスト★" :
                p.AmOwner || !Data.Data.Enable ? string.Empty :
                Main.IsAgree(p.Puid) ? "<color=#55F>MOD利用者" : "<color=#F00>未同意") + "</size>";
        }

        string level = ShipStatus.Instance != null ? string.Empty : $"<color=#FF0>({p.Data.PlayerLevel})</color>";
        string name = p.Data.PlayerName + level;

        return status.IsNullOrWhiteSpace() ? name : $"{status}</color><size=1><br></size>{name}<br><br>";
    }

    private static string? GetRole(PlayerControl p2, bool openData, bool updateTask = false)
    {
        DataSystem? d1 = Pd.GetDataName(PlayerControl.LocalPlayer.Data.PlayerName);
        DataSystem? d2 = Pd.GetDataName(p2.Data.PlayerName);
        if (d1 == null || d2 == null) return null;

        string text = string.Empty;
        
        if (Gm.Mode == 2 && Pairs.GetPair(d1.Pc.PlayerId) == d2.Pc.PlayerId) text += "<size=1.4><color=#0F0>[ペア]</color></size>";
        if (openData)
        {
            text += "<size=1.7>" + (d2.Team == 1 ? "<color=#F00>" : d2.Role.Equals("クルー") ? "<color=#0AA>" : "<color=#0FF>") + d2.Role + "</color></size>";
            text += "<size=1.4>" + Main.GetTask(p2, updateTask) + "</size>";
        }
        
        return text;
    }
}
