using Identity.data;
using Identity.Mode;
using Identity.Other;
using Identity.System;
using TMPro;
using UnityEngine;

namespace Identity.UI;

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
        
        bool dataOpen = pd1 != null && pd1.Status != 1 || pd1 == pd2;
                        // || isHaS && PlayerControl.LocalPlayer.Data.Role.Role != RoleTypes.Impostor;

        if (isHaS || pd1 != null && pd1.Status != 1)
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
            else status = "<size=2>" + (p.OwnerId == AmongUsClient.Instance.HostId ? "<color=#FF0>★ホスト★" : p.AmOwner || !Data.Data.Enable ? string.Empty : "<color=#55F>参加者</size>");
        }

        string suffix = ShipStatus.Instance != null ? Input.GetKey(KeyCode.LeftControl) && pd2?.Status != null && pd2.Status != 1 ? $"<color=#FF0>({Main.GetStatus(pd2.Status)})</color>" : string.Empty : $"<color=#FF0>({p.Data.PlayerLevel})</color>";
        string name = (pd1 != pd2 && pd1?.Status == 1 && Memo.Select != null && Memo.Select.Value == p.PlayerId ? "<color=#F0F><size=85%>A・Dで役職メモを変更</size></color>" : p.Data.PlayerName) + suffix;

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
        if (d1 != d2)
        {
            string role = Memo.RoleMemo(d2.Pc.PlayerId);
            if (!role.IsNullOrWhiteSpace()) text += "<size=1.7><" + (role.Equals("インポスター") || role.Equals("怪しい") ? "<color=#F00>" : role.Equals("確白クルー") ? "<color=#0AA>" : "<color=#0FF>") + role + "</color></size>>";
            else if (d1.Status == 1 && Memo.Select != null && Memo.Select.Value == d2.Pc.PlayerId) text += "<color=#777>不明</color>";
        }
        
        return text;
    }
}
