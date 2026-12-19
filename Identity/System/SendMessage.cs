using System.Collections.Generic;
using Hazel;

namespace Identity.System;

public static class SendMessage
{
    private static readonly Queue<string> Queue1 = new();
    private static readonly Queue<string[]> Queue2 = new();
    private static float _q;

    private static int Ql() { return Queue1.Count + Queue2.Count; }

    public static void SendChat(string t)
    {
        Queue1.Enqueue(t);
        if (Ql() == 1 && _q <= 0) Send();
    }

    public static void SendChat(PlayerControl pc, string t) => SendChat(pc, "", t);
    public static void SendChat(PlayerControl pc, string t1, string t2)
    {
        PlayerControl host = PlayerControl.LocalPlayer;
        if (host == null || host.Data == null) return;
        
        if (pc.AmOwner)
        {
            string orig = host.Data.PlayerName;
            string t;
            if (!t1.Equals(""))
            {
                host.Data.PlayerName = $"<size=2.5><color=#0FF>{t1}</color></size>";
                t = "<br>";
            }
            else t = "";

            DestroyableSingleton<HudManager>.Instance?.Chat?.AddChat(host, $"{t}{t2}");
            host.Data.PlayerName = orig;
            return;
        }

        Queue2.Enqueue([pc.OwnerId.ToString(), t1, t2]);
        if (Ql() == 1 && _q <= 0) Send();
    }

    public static void Clear()
    {
        Queue1.Clear();
        Queue2.Clear();
        _q = 0;
    }

    public static void TimeSet(string t)
    {
        float time = (float)t.Length / 90 + 1.25f;
        if (_q < time) _q = time;
    }

    public static void Timer(float t)
    {
        _q -= t; 
        if (_q <= 0 && Ql() > 0) Send();
    }

    private static void Send()
    {
        string t;
        
        if (Queue1.Count > 0)
        {
            t = Queue1.Dequeue();
            PlayerControl.LocalPlayer.RpcSendChat(t);
        }
        else t = SendPlayer();

        TimeSet(t);
    }

    private static string SendPlayer()
    {
        string[] data = Queue2.Dequeue();

        string text = !data[1].IsNullOrWhiteSpace() ? $"【{data[1]}】\n{data[2]}" : data[2];
        if (text.Length > 100) text = text.Substring(0, 97) + "...";
        
        MessageWriter writer = AmongUsClient.Instance.StartRpcImmediately(PlayerControl.LocalPlayer.NetId, (byte)RpcCalls.SendChat, SendOption.Reliable, int.Parse(data[0]));
        writer.Write(text);
        AmongUsClient.Instance.FinishRpcImmediately(writer);

        return data[2];
    }
}