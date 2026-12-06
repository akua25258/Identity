using System.Linq;

namespace Identity;

public static class Command
{
    private static string _c = string.Empty;

    public static void Send(ChatController __instance, PlayerControl p, string t)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
        if (p == null || string.IsNullOrWhiteSpace(t)) return;
        _c = t;

        if (Equal("/debug")) {
            if (IsHost(p, null)) for (byte i = 0; i < 10; i++)
            {
                SendMessage.SendChat($"全体チャットテスト{i}\n\nああああああああああ\nああああああああああ\nああああああああああ\nああああああああああ");
                foreach (PlayerControl p2 in PlayerControl.AllPlayerControls) SendMessage.SendChat(p2, $"個人チャットテスト{i}", "ああああああああああ\nああああああああああ\nああああああああああ\nああああああああああ\nああああああああああ");
            }
        } else if (Equal("/end") || Equal("/finish")) {
            if (IsHost(p, true)) IdentitySystem.ForceFinish();
        } else if (Equal("/next")) {
            if (IsHost(p, true))
            {
                var meetingHud = MeetingHud.Instance;
                if (meetingHud != null) meetingHud.ForceSkipAll();
                else SendMessage.SendChat(p, "", "会議中でのみ実行できます。");
            }
        } else if (Equal("/") || Equal("/help")) {
            string result = "/" + string.Join("\n/", Data.Commands.Select(row => string.Join(" : ", row)));
            SendMessage.SendChat(p, "", result);
        } else if (Equal("/v") || Equal("/update")) {
            SendMessage.SendChat(p, "アップデート情報", Data.UpdateLogs);
        } else if (Equal("/g") || Equal("/gamemode")) {
            SendMessage.SendChat(p, $"ゲームモード: {Data.Gamemode[Data.Mode][0]}", Data.Gamemode[Data.Mode][1]);
        } else if (Equal("/gl")) {
            string result = string.Empty;
            for (byte i = 0; i < Data.Gamemode.Length; i++) result += $"/g {i} : {Data.Gamemode[i][0]}\n";
            result += "\n/gs (ID) で変更（ホスト限定）";
            SendMessage.SendChat(p, "ゲームモード一覧", result);
        } else if (Equal("/r") || Equal("/result")) {
            IdentitySystem.SendResult(p);
        } else {
            for (byte i = 0; i < Data.Gamemode.Length; i++)
            {
                if (Equal($"/g {Data.Gamemode[i]}") ||
                    Equal($"/gamemode {Data.Gamemode[i]}") ||
                    Equal($"/g {i}") ||
                    Equal($"/gamemode {i}")) {
                    SendMessage.SendChat(p, $"ゲームモード: {Data.Gamemode[i][0]}", Data.Gamemode[i][1]);
                    return;
                } if (Equal($"/gs {i}") || Equal($"/gs {Data.Gamemode[i]}"))
                    if (IsHost(p, false))
                    {
                        Data.Mode = i;
                        SendMessage.SendChat($"【変更】ゲームモードを変更しました。\n現在のモード: {Data.Gamemode[i][0]}");
                        SendMessage.SendChat($"【ゲームモード: {Data.Gamemode[i][0]}】\n{Data.Gamemode[i][1]}");
                        return;
                    }
            }
            
            SendMessage.TimeSet(_c.Trim());
        }
    }

    private static bool Equal(string t)
    {
        if (_c.Trim().Equals(t, System.StringComparison.OrdinalIgnoreCase)) return true;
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
