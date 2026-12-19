using System.Collections.Generic;
using System.Linq;
using System.Text;
using AmongUs.GameOptions;
using Identity.AntiCheat;
using Identity.data;
using Identity.Mode;
using InnerNet;

namespace Identity.System;

public static class Main
{
    public static Ac? Ac;
    
    public static string GetStatus(byte status)
    {
        return status switch
        {
            0 => "その他",
            1 => "生存",
            2 => "キル",
            3 => "追放",
            4 => "退室",
            _ => "エラー"
        };
    }
    
    public static void SetResult()
    {
        StringBuilder sb = new();
        sb.Clear();
        
        string winner = GetWinner();
        string reason = GetReason();
        
        if (Data.Data.IsForceEnded) sb.Append("ホストによって強制終了（廃村）しました。");
        else sb.Append($"{reason}によって{winner}の勝利");
        sb.Append("\n");
        
        if (GameOptionsManager.Instance.CurrentGameOptions.GameMode == GameModes.HideNSeek)
        {
            string imposter = "";
            HashSet<string> survivor = new();
            foreach (DataSystem d in Pd.GetAllData())
            {
                if (d.Role.Equals("インポスター")) imposter = d.Name;
                else if (!d.Pc.Data.Disconnected && !d.Pc.Data.IsDead) survivor.Add(d.Name);
            }

            sb.Append($"鬼: {imposter}");
            sb.Append("\n\n生存者");
            if (survivor.Any()) foreach (string name in survivor) {
                DataSystem? d = Pd.GetDataName(name);
                if (d == null) continue;
                string status = d.Task > 0 && d.Task == d.MaxTask ? "【タスク達成】" : string.Empty;
                sb.Append($"\n・{name}{status}");
            } else sb.Append("\n全滅！生存者なし！");
        } else {
            if (Gm.Mode == 2) sb.Append(Pairs.PairList(true, true));
            else foreach (DataSystem d in Pd.GetAllData()) if (!d.Role.Equals("クルー")) sb.Append($"\n{d.Color}（{d.Role}）");
        }
        
        Data.Data.ResultText = sb.ToString();
        
        // ------------------------------
        
        StringBuilder t = new();
        t.Clear();
        
        foreach (DataSystem p in Pd.GetAllData())
        {
            string color = p.Team == 1 ? "<color=#F00>" : p.Role.Equals("クルー") ? "<color=#0AA>" : "<color=#0FF>";
            string player = p.Color + new string('　', 4 - p.Color.Length);
            string role = p.Role + new string('　', 8 - p.Role.Length);
            t.AppendLine($"{color}{GetStatus(p.Status)} | {player} | {role}" + (p.Team == 0 ? $" | {p.Task}/{p.MaxTask}" : string.Empty) + "</color>");
        }
        
        Data.Data.ResultList = t.ToString();
    }
    
    private static string GetWinner()
    {
        EndGameResult? r = Data.Data.Result;
        if (r == null) return "不明(データがありません)";
        
        GameOverReason reason = r.GameOverReason;
        switch (reason)
        {
            case GameOverReason.CrewmatesByVote:
            case GameOverReason.CrewmatesByTask:
            case GameOverReason.ImpostorDisconnect:
            case GameOverReason.HideAndSeek_CrewmatesByTimer:
                return "クルーメイト";
            case GameOverReason.ImpostorsByVote:
            case GameOverReason.ImpostorsByKill:
            case GameOverReason.ImpostorsBySabotage:
            case GameOverReason.CrewmateDisconnect:
            case GameOverReason.HideAndSeek_ImpostorsByKills:
                return "インポスター";
            default:
                return $"不明({reason})";
        }
    }

    private static string GetReason()
    {
        EndGameResult? r = Data.Data.Result;
        if (r == null) return "不明(データがありません)";
        
        GameOverReason reason = r.GameOverReason;
        switch (reason)
        {
            case GameOverReason.CrewmatesByVote:
                return "投票";
            case GameOverReason.CrewmatesByTask:
                return "タスク完了";
            case GameOverReason.CrewmateDisconnect:
                return "退室";
            case GameOverReason.HideAndSeek_CrewmatesByTimer:
                return "時間切れ";
            case GameOverReason.ImpostorsByVote:
                return "間違った投票";
            case GameOverReason.ImpostorsByKill:
                return "殺害";
            case GameOverReason.ImpostorsBySabotage:
                return "サボタージュ";
            case GameOverReason.ImpostorDisconnect:
                return "退室";
            case GameOverReason.HideAndSeek_ImpostorsByKills:
                return "全員殺害";
            default:
                return $"不明({reason})";
        }
    }

    public static void ForceFinish()
    {
        if (!Data.Data.Enable || AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
        if (GameManager.Instance == null) return;
        if (ShipStatus.Instance == null || !Data.Data.InGame)
        {
            SendMessage.SendChat(PlayerControl.LocalPlayer, "ゲーム中でのみ実行できます。");
            return;
        }
        
        Data.Data.IsForceEnded = true;
        GameManager.Instance.RpcEndGame(GameOverReason.ImpostorDisconnect, false);
    }

    public static void KickPlayer(PlayerControl pc)
    {
        Data.Data.BanPlayers.Add(pc.Puid);
        AmongUsClient.Instance.KickPlayer(pc.Data.ClientId, false);
    }

    private static class ChatManagerHelper
    {
        public static void EnableChat()
        {
            var hud = DestroyableSingleton<HudManager>.Instance;
            if (hud != null && hud.Chat != null)
            {
                hud.Chat.gameObject.SetActive(true);
                hud.Chat.SetVisible(true);
            }
        }
    }

    public static void SendWelcome(PlayerControl p)
    {
        string id = p.Puid;

        if (Data.Data.AllPlayers.Contains(id))
        {
            if (p.AmOwner)
            {
                if (Data.Data.NormalRoom) MessageList.Result(p);
                else GameStartManagerUpdatePatch.StartDelayTimer();
            }

            Data.Data.AllPlayers.Remove(id);
            return;
        }
        
        if (!Data.Data.Enable) return;
        
        if (!p.AmOwner)
        {
            MessageList.LobbyMessage(p);
            return;
        }

        string roomCode = GameCode.IntToGameName(AmongUsClient.Instance.GameId);
        if (roomCode == null) return;

        var hud = DestroyableSingleton<HudManager>.Instance;
        if (hud != null && hud.Chat != null)
        {
            ChatManagerHelper.EnableChat();
            string orig = p.Data.PlayerName;
            p.Data.PlayerName =
                $"<size=5><color=#F00>Identity Mod</color></size><br><color=#F55>v{Data.Data.Version}</color><size=5><br></size><color=#0FF>このMODは akua25258 が作成しました。</color></size><br><color=#FF0>詳細は /help コマンドを実行してください。<br>廃村は 両シフト同時押し で実行できます。</color><br><br><size=2.5><color=#0F0>ルームコード:</size><br><size=5>{roomCode}</color></size>";
            hud.Chat.AddChat(p, "");
            p.Data.PlayerName = orig;
        }
    }

    public static int GetTaskComp(PlayerControl p)
    {
        if (p.Data == null || p.Data.Tasks == null) return 0;
        
        var tasks = p.Data.Tasks;
        if (tasks.Count <= 0) return 0;
        
        int comp = 0;
        foreach (var taskInfo in tasks)
        {
            if (taskInfo == null) continue;
            if (taskInfo.Complete) comp++;
        }
        
        return comp;

    }

    public static string GetTask(PlayerControl p, bool updateTask = false , bool noColor = false)
    {
        if (p.Data == null) return string.Empty;
        DataSystem? d = Pd.GetDataName(p.Data.PlayerName);
        if (d == null || d.Team == 1) return string.Empty;

        var tasks = p.Data.Tasks;
        int comp;
        int total;

        if (updateTask) {
            total = tasks.Count;
            comp = GetTaskComp(p);

            if (total > 0)
            {
                d.Task = comp;
                d.MaxTask = total;
            }
        } else {
            comp = d.Task;
            total = d.MaxTask;
        }
        
        string color = noColor ? string.Empty : comp == total ? "<color=#0F0>" : "<color=#FF0>";
        
        return $"{color}({comp}/{total})" + (noColor ? string.Empty :"</color>");
    }

    // public static bool IsNewUser(string p) { return string.IsNullOrEmpty(p) || !Json.Puid().Contains(p); }
}