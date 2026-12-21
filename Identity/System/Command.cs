using System;
using System.Linq;
using Identity.Mode;

namespace Identity.System;

public static class Command
{
    private static string _c = string.Empty;

    public static void Send(PlayerControl p, string t)
    {
        _c = t;
        
        if (Equal("/normal")) {
            SendMessage.SendChat("バニラ向けのModの機能を無効化しました。");
            Data.Data.NormalRoom = true;
            SendMessage.SendChat(p, "ノーマルモードに切り替えました", "バニラ向けのModの機能を無効化しました。\n導入者向けの機能は有効化されてます。");
            Data.Data.Enable = false;
        } else if (Equal("/ac")) {
            if (!IsHost(p)) return;
            if (Main.Ac != null) SendMessage.SendChat(p, "アンチチートは既に有効化されてます。");
            else Main.Ac = new();
        } else if (Equal("/debug")) {
            if (!IsHost(p, false)) return;
            for (byte i = 0; i < 15; i++) Data.Data.Debug = !Data.Data.Debug;
            SendMessage.SendChat(p, "デバッグモードを <b>" + (Data.Data.Debug ? "<color=#090>有効" : "<color=#F00>無効") + "</color></b> にしました。");
        } else if (Equal("/debug 1")) {
            if (IsHost(p)) for (byte i = 0; i < 15; i++)
            {
                SendMessage.SendChat($"全体チャットテスト{i}\n\nああああああああああ\nああああああああああ\nああああああああああ\nああああああああああ");
                foreach (PlayerControl p2 in PlayerControl.AllPlayerControls) SendMessage.SendChat(p2, $"個人チャットテスト{i}", "ああああああああああ\nああああああああああ\nああああああああああ\nああああああああああ\nああああああああああ");
            }
        } else if (Equal("/finish")) {
            if (IsHost(p, true)) Main.ForceFinish();
        } else if (Equal("/next") || Equal("/end")) {
            if (IsHost(p, true))
            {
                var meetingHud = MeetingHud.Instance;
                if (meetingHud != null) meetingHud.ForceSkipAll();
                else SendMessage.SendChat(p, "会議中でのみ実行できます。");
            }
        } else if (Equal("/") || Equal("/help")) {
            string result = "/" + string.Join("\n/", Data.Data.Commands.Select(row => string.Join(" : ", row)));
            SendMessage.SendChat(p, result);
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
            if (!IsHost(p)) return;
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
            
            if (_c.Contains("公開") && DestroyableSingleton<LobbyBehaviour>.Instance != null && !p.AmOwner) MessageList.ReplyMessage(p);
            if (_c.Contains("ルール") || _c.Contains("ルル") || _c.Contains("るーる") || _c.Contains("るる")) MessageList.Rule(p);
            
            // if (!p.AmOwner && !Json.Load().TryGetValue(p.Puid, out _))
            // {
            //     MessageList.AgreeMessage(p);
            //     SendMessage.SendChat(PlayerControl.LocalPlayer, "利用規約の同意を確認", $"{p.Data.PlayerName} が同意しました。");
            // }
            
            if (p.AmOwner) SendMessage.TimeSet(_c.Trim());
        }
    }

    private static bool Equal(string t)
    {
        if (_c.Trim().Equals(t, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    private static bool IsHost(PlayerControl p, bool? inGame = null)
    {
        if (!p.AmOwner)
        {
            SendMessage.SendChat(p, "ホスト限定のコマンドです。");
            return false;
        }

        if (inGame != null)
        {
            if (inGame.Value && ShipStatus.Instance == null) {
                SendMessage.SendChat(p, "ゲーム内でのみ実行できます。");
                return false;
            } if (!inGame.Value && ShipStatus.Instance != null) {
                SendMessage.SendChat(p, "ロビー内でのみ実行できます。");
                return false;
            }
        }
        return true;
    }
}
