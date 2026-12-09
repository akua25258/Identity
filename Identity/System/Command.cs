using System;
using System.Linq;
using Identity.Data;
using Identity.Mode;
using Identity.System;

namespace Identity;

public static class Command
{
    private static string _c = string.Empty;

    public static void Send(ChatController instance, PlayerControl p, string t)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
        if (p == null || string.IsNullOrWhiteSpace(t)) return;
        _c = t;

        if (_c.Contains("公開")) {
            if (DestroyableSingleton<LobbyBehaviour>.Instance != null && !p.AmOwner) MessageList.ReplyMessage(p);
        } else if (Equal("/debug")) {
            if (IsHost(p, null)) for (byte i = 0; i < 15; i++)
            {
                SendMessage.SendChat($"全体チャットテスト{i}\n\nああああああああああ\nああああああああああ\nああああああああああ\nああああああああああ");
                foreach (PlayerControl p2 in PlayerControl.AllPlayerControls) SendMessage.SendChat(p2, $"個人チャットテスト{i}", "ああああああああああ\nああああああああああ\nああああああああああ\nああああああああああ\nああああああああああ");
            }
        } else if (Equal("/end") || Equal("/finish")) {
            if (IsHost(p, true)) Main.ForceFinish();
        } else if (Equal("/next")) {
            if (IsHost(p, true))
            {
                var meetingHud = MeetingHud.Instance;
                if (meetingHud != null) meetingHud.ForceSkipAll();
                else SendMessage.SendChat(p, "", "会議中でのみ実行できます。");
            }
        } else if (Equal("/") || Equal("/help")) {
            string result = "/" + string.Join("\n/", Data.Data.Commands.Select(row => string.Join(" : ", row)));
            SendMessage.SendChat(p, "", result);
        } else if (Equal("/v") || Equal("/update")) {
            SendMessage.SendChat(p, "アップデート情報", Data.Data.UpdateLogs);
        } else if (Equal("/g") || Equal("/gamemode")) {
            SendMessage.SendChat(p, $"ゲームモード: {Data.Data.GamemodeClassic[Gm.Mode][0]}", Data.Data.GamemodeClassic[Gm.Mode][1]);
        } else if (Equal("/gl")) {
            string result = string.Empty;
            for (byte i = 0; i < Data.Data.GamemodeClassic.Length; i++) result += $"/g {i} : {Data.Data.GamemodeClassic[i][0]}\n";
            result += "\n/gs (ID) で変更（ホスト限定）";
            SendMessage.SendChat(p, "ゲームモード一覧", result);
        } else if (Equal("/rank")) {
            MessageList.Rank(p);
        } else if (Equal("/r") || Equal("/result")) {
            MessageList.Result(p);
        } else if (Equal("/reset")) {
            if (!IsHost(p, null)) return;
            Data.Data.BanPlayers.Clear();
            MessageList.SendResetMessage(p);
        } else {
            for (byte i = 0; i < Data.Data.GamemodeClassic.Length; i++)
            {
                if (Equal($"/g {Data.Data.GamemodeClassic[i]}") ||
                    Equal($"/gamemode {Data.Data.GamemodeClassic[i]}") ||
                    Equal($"/g {i}") ||
                    Equal($"/gamemode {i}")) {
                    SendMessage.SendChat(p, $"ゲームモード: {Data.Data.GamemodeClassic[i][0]}", Data.Data.GamemodeClassic[i][1]);
                    return;
                } if (Equal($"/gs {i}") || Equal($"/gs {Data.Data.GamemodeClassic[i]}"))
                    if (IsHost(p, false))
                    {
                        Gm.Mode = i;
                        SendMessage.SendChat($"【変更】ゲームモードを変更しました。\n現在のモード: {Data.Data.GamemodeClassic[i][0]}");
                        SendMessage.SendChat($"【ゲームモード: {Data.Data.GamemodeClassic[i][0]}】\n{Data.Data.GamemodeClassic[i][1]}");
                        return;
                    }
            }
            
            if (!p.AmOwner && !Json.Load().TryGetValue(p.Puid, out _))
            {
                Json.SetData(p, true);
                MessageList.AgreeMessage(p);
                SendMessage.SendChat(PlayerControl.LocalPlayer, "利用規約の同意を確認", $"{p.Data.PlayerName} が同意しました。");
            }
            
            if (p.AmOwner) SendMessage.TimeSet(_c.Trim());
        }
    }

    private static bool Equal(string t)
    {
        if (_c.Trim().Equals(t, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    private static bool IsHost(PlayerControl p, bool? inGame)
    {
        if (!p.AmOwner)
        {
            SendMessage.SendChat(p, "", "ホスト限定のコマンドです。");
            return false;
        }

        if (inGame != null)
        {
            if (inGame.Value && ShipStatus.Instance == null) {
                SendMessage.SendChat(p, "", "ゲーム内でのみ実行できます。");
                return false;
            } if (!inGame.Value && DestroyableSingleton<LobbyBehaviour>.Instance == null) {
                SendMessage.SendChat(p, "", "ロビー内でのみ実行できます。");
                return false;
            }
        }
        return true;
    }
}
