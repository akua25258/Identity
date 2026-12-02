using System.Collections.Generic;
using System.Linq;
using System.Text;
using AmongUs.GameOptions;
using Hazel;
using InnerNet;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Identity;

using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using TMPro;

public static class IdentitySystem
{
    public static string GetWinner()
    {
        EndGameResult? r = Data.Result;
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

    public static string GetReason()
    {
        EndGameResult? r = Data.Result;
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
                return "逃走成功";
            case GameOverReason.ImpostorsByVote:
                return "追放";
            case GameOverReason.ImpostorsByKill:
                return "殺害";
            case GameOverReason.ImpostorsBySabotage:
                return "サボタージュ";
            case GameOverReason.ImpostorDisconnect:
                return "退室";
            case GameOverReason.HideAndSeek_ImpostorsByKills:
                return "全員確保";
            default:
                return $"不明({reason})";
        }
    }

    public static void SetResult()
    {
        StringBuilder sb = new();
        sb.Clear();
        
        string winner = GetWinner();
        string reason = GetReason();
        
        if (Data.IsForceEnded) sb.Append("ホストによって強制終了（廃村）しました。");
        else sb.Append($"{reason}によって{winner}の勝利");
        sb.Append("\n");
        
        if (GameOptionsManager.Instance.CurrentGameOptions.GameMode == GameModes.HideNSeek)
        {
            string imposter = "";
            HashSet<string> survivor = new();
            foreach (DataSystem d in Pd.GetAllData())
            {
                if (d.Role == null) continue;
                if (d.Role.Equals("インポスター")) imposter = d.Name;
                else if (!d.Pc.Data.Disconnected && !d.Pc.Data.IsDead) survivor.Add(d.Name);
            }

            sb.Append($"鬼: {imposter}");
            sb.Append("\n\n【生存者】");
            if (survivor.Any()) foreach (string name in survivor) sb.Append($"\n・{name}");
            else sb.Append("\n全滅！生存者なし！");
        } else foreach (DataSystem d in Pd.GetAllData()) if (d.Role != null) if (!d.Role.Equals("クルー")) sb.Append($"\n{d.Pc.Data.GetPlayerColorString()}（{d.Role}）");
        
        Data.ResultText = sb.ToString();
    }

    public static void SendResult(PlayerControl p)
    {
        if (Data.ResultText != null) GlobalChatCommandPatch.SendChat(p, null, Data.ResultText);
        else GlobalChatCommandPatch.SendChat(p, null, "リザルトが保存されてません。");
    }

    public static void ForceFinish()
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
        if (GameManager.Instance == null) return;
        if (ShipStatus.Instance == null || !Data.InGame)
        {
            GlobalChatCommandPatch.SendChat(PlayerControl.LocalPlayer, null, "ゲーム中でのみ実行できます。");
            return;
        }
        
        Data.IsForceEnded = true;
        GameManager.Instance.RpcEndGame(GameOverReason.ImpostorDisconnect, false);
    }

    public static void SendWelcome(PlayerControl p)
    {
        Pd.AddData(p);
        byte id = p.PlayerId;

        if (Data.AllPlayers.Contains(id))
        {
            if (p.AmOwner) GameStartManagerUpdatePatch.StartDelayTimer();
            Data.AllPlayers.Remove(id);
            return;
        }
        
        if (!p.AmOwner)
        {
            GlobalChatCommandPatch.SendChat(p, null, "この部屋は非公式MOD部屋です。\n望まない方は別の部屋への移動をお願いします。\n\n/help でコマンドリストを表示\n\nこのMODは動作が不安定です。\n急にホストが落ちる場合があります。");
            return;
        }

        if (Data.Enable) return;
        Data.OriginalName = p.Data.PlayerName;
        
        string roomCode = GameCode.IntToGameName(AmongUsClient.Instance.GameId);
        if (roomCode == null) return;

        var hud = DestroyableSingleton<HudManager>.Instance;
        if (hud != null && hud.Chat != null)
        {
            Data.Enable = true;
            ChatManagerHelper.EnableChat();
            p.Data.PlayerName =
                $"<size=5><color=#F00>Identity Mod</color></size><br><color=#F55>v{Data.Version}</color><size=5><br></size><color=#0FF>このMODはakua25258が作成しました。</color></size><br><color=#FF0>詳細は /help コマンドを実行してください。</color><br><br><size=2.5><color=#0F0>ルームコード:</size><br><size=5>{roomCode}</color></size>";
            hud.Chat.AddChat(p, "");
            p.Data.PlayerName = Data.OriginalName;
        }
    }
}

public static class ChatManagerHelper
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

[BepInPlugin(Data.Guid, Data.Name, Data.Version)]
[BepInProcess("Among Us.exe")]
public class Identity : BasePlugin
{
    private Harmony? _harmony;
    public static Identity? Instance { get; private set; }
    public static TextMeshProUGUI? WatermarkText { get; private set; }

    public override void Load()
    {
        Instance = this;
        Log.LogInfo($"成功。{Data.Name} MODを起動しました。");

        _harmony = new Harmony(Data.Guid);
        _harmony.PatchAll();

        SceneManager.add_sceneLoaded((UnityEngine.Events.UnityAction<Scene, LoadSceneMode>)OnSceneLoaded);
    }
    
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.ExitGame))]
    public static class ExitGameResetPatch
    {
        public static void Postfix()
        {
            Data.InGame = false;
            Data.Enable = false;
            Data.AllPlayers.Clear();
            Pd.GetAllData().Clear();
            Data.Result = null;
            Data.ResultText = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Log.LogInfo($"シーンが切り替わりました: {scene.name}");
        if (scene.name == "MainMenu" || scene.name == "OnlineGame" || scene.name.Contains("Game"))
        {
        }
    }

    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.Awake))]
    public static class AmongUsClientAwakePatch
    {
        public static void Postfix(AmongUsClient __instance)
        {
            ModManager.Instance.ShowModStamp();
        }
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.SetName))]
public static class PlayerSetNameChatPatch
{
    public static void Postfix(PlayerControl __instance)
    {
        if (__instance == null || AmongUsClient.Instance == null) return;
        if (DestroyableSingleton<LobbyBehaviour>.Instance == null) return;
        if (Pd.GetData(__instance.PlayerId) == null && Data.AllPlayers.Contains(__instance.PlayerId)) return;
        IdentitySystem.SendWelcome(__instance);
    }
}

[HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat))]
public static class GlobalChatCommandPatch
{
    private static string c;
    public static void Postfix(ChatController __instance, PlayerControl sourcePlayer, string chatText)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
        if (sourcePlayer == null || string.IsNullOrWhiteSpace(chatText)) return;
        c = chatText;

        if (Equal("/") || Equal("/help")) {
            string result = "/" + string.Join("\n/", Data.Commands.Select(row => string.Join(" : ", row)));
            SendChat(sourcePlayer, "コマンド一覧", result);
        }
        else if (Equal("/end") || Equal("/finish")) {
            if (IsHost(sourcePlayer, false)) return;
            IdentitySystem.ForceFinish();
        } else if (Equal("/g") || Equal("/gamemode")) {
            SendChat(sourcePlayer, $"ゲームモード: {Data.Gamemode[Data.Mode][0]}", Data.Gamemode[Data.Mode][1]);
        } else if (Equal("/gl")) {
            string result = "";
            for (byte i = 0; i < Data.Gamemode.Length; i++) result += $"/g {i} : {Data.Gamemode[i][0]}\n";
            result += "\n/gs (ID) で変更（ホスト限定）";
            SendChat(sourcePlayer, "ゲームモード一覧", result);
        } else if (Equal("/r") || Equal("/result")) {
            IdentitySystem.SendResult(sourcePlayer);
        } else {
            for (byte i = 0; i < Data.Gamemode.Length; i++)
            {
                if (Equal($"/g {Data.Gamemode[i]}") ||
                    Equal($"/gamemode {Data.Gamemode[i]}") ||
                    Equal($"/g {i}") ||
                    Equal($"/gamemode {i}"))
                    SendChat(sourcePlayer, $"ゲームモード: {Data.Gamemode[i][0]}", Data.Gamemode[i][1]);
                if (Equal($"/gs {i}") ||
                    Equal($"/gs {Data.Gamemode[i]}"))
                    PlayerControl.LocalPlayer.RpcSendChat($"{Data.Gamemode[i][0]}");
            }
        }
    }

    public static bool Equal(string t)
    {
        if (c.Trim().Equals(t, System.StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    public static bool IsHost(PlayerControl p, bool? t)
    {
        if (!p.AmOwner)
        {
            SendChat(p, null, "ホスト限定のコマンドです。");
            return false;
        }

        if (t != null)
        {
            if (t.Value && ShipStatus.Instance == null) {
                SendChat(p, null, "ゲーム内でのみ実行できます。");
                return false;
            } if (!t.Value && DestroyableSingleton<LobbyBehaviour>.Instance == null) {
                SendChat(p, null, "ロビー内でのみ実行できます。");
                return false;
            }
        }
        return true;
    }

    public static void SendChat(PlayerControl targetPlayer, string? senderName, string message)
    {
        var hostPlayer = PlayerControl.LocalPlayer;
        if (hostPlayer == null || hostPlayer.Data == null || targetPlayer == null) return;
        
        if (targetPlayer.AmOwner)
        {
            string orig = hostPlayer.Data.PlayerName;
            string t;
            if (!senderName.IsNullOrWhiteSpace()) {
                hostPlayer.Data.PlayerName = $"<size=2.5><color=#0FF>{senderName}</color></size>";
                t = "<br>";
            } else t = "";
            DestroyableSingleton<HudManager>.Instance?.Chat?.AddChat(hostPlayer, $"{t}{message}");
            hostPlayer.Data.PlayerName = orig;
            return;
        }

        string text;
        if (senderName.IsNullOrWhiteSpace()) text = message;
        else text = $"【== {senderName} ==】\n{message}";
        
        if (text.Length > 100) text = text.Substring(0, 97) + "...";
        
        int targetClientId = targetPlayer.OwnerId;

        MessageWriter writer = AmongUsClient.Instance.StartRpcImmediately(hostPlayer.NetId, (byte)RpcCalls.SendChat, SendOption.Reliable, targetClientId);
        writer.Write(text);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.MurderPlayer))]
public static class MurderPlayerPatch
{
    public static void Postfix(PlayerControl __instance, [HarmonyArgument(0)] PlayerControl target)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
        if (__instance == null || target == null) return;

        DataSystem? v = Pd.GetData(target.PlayerId);
        if (v != null) v.Status = 2;
    }
}

[HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
public static class OnMeeting
{
    public static void Postfix(MeetingHud __instance)
    {
        Data.Day++;
        BepInEx.Logging.Logger.CreateLogSource($"会議フェーズ Day{Data.Day}");
        foreach (PlayerControl p in PlayerControl.AllPlayerControls)
        {
            DataSystem? d = Pd.GetData(p.PlayerId);
            if (d == null) continue;
        }
    }
}

[HarmonyPatch(typeof(TrackerRole), nameof(TrackerRole.SetPlayerTarget))]
public static class TrackerSetTargetPatch
{
    public static void Postfix(TrackerRole __instance, [HarmonyArgument(0)] PlayerControl target)
    {
        if (__instance == null || __instance.Player == null) return;
        if (target == null) return;
    }
}

[HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.OnDestroy))]
public static class IntroCutsceneEndPatch
{
    public static void Postfix()
    {
        Data.Day = 0;
        Data.IsForceEnded = false;
        Data.AllPlayers.Clear();
        foreach (PlayerControl p in PlayerControl.AllPlayerControls) Data.AllPlayers.Add(p.PlayerId);
        Role.UpdateRole();
        Data.InGame = true;
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
public static class OnGameEndPatch
{
    public static void Prefix(AmongUsClient __instance, [HarmonyArgument(0)] EndGameResult? endGameResult)
    {
        if (endGameResult == null) return;
        Data.Result = endGameResult;
        IdentitySystem.SetResult();
    }
}

[HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.Update))]
public static class GameStartManagerUpdatePatch
{
    private static float _delayTimer;
    private static bool _isWaiting;

    public static void Postfix(GameStartManager __instance)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost || __instance.StartButton == null) return;
        __instance.StartButton.gameObject.SetActive(true);
        __instance.StartButton.enabled = true;
        __instance.StartButton.SetButtonEnableState(true);
        
        if (!_isWaiting) return;

        if (_delayTimer > 1f) _delayTimer -= Time.deltaTime;
        else
        {
            _isWaiting = false;

            var hostPlayer = PlayerControl.LocalPlayer;
            string? result = Data.ResultText;
            if (hostPlayer != null && !string.IsNullOrEmpty(result))
            {
                if (result.Length > 100) result = result.Substring(0, 97) + "...";
                hostPlayer.RpcSendChat(result);
            }
        }
    }

    public static void StartDelayTimer()
    {
        _delayTimer = 5.0f;
        _isWaiting = true;
    }
}
    
[HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.BeginGame))]
public static class GameStartManagerBeginGamePatch
{
    public static bool Prefix(GameStartManager __instance)
    {
        if (AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost)
        {
            AmongUsClient.Instance.StartGame();
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnPlayerLeft))]
public static class OnPlayerLeftPatch
{
    public static void Postfix(AmongUsClient __instance, [HarmonyArgument(0)] ClientData? data, [HarmonyArgument(1)] DisconnectReasons reason)
    {
        if (data == null || data.Character == null) return;

        PlayerControl leftPlayer = data.Character;
        byte playerId = leftPlayer.PlayerId;
        string playerName = data.PlayerName;
        DataSystem? pd = Pd.GetData(playerId);
        if (pd == null) return;
        pd.Status = 1;
    }
}

[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
public static class ForceEndInputPatch
{
    public static void Postfix(HudManager __instance)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;

        bool leftShift = Input.GetKey(KeyCode.LeftShift);
        bool rightShift = Input.GetKey(KeyCode.RightShift);

        if ((Input.GetKeyDown(KeyCode.LeftShift) && rightShift) || (Input.GetKeyDown(KeyCode.RightShift) && leftShift))
        {
            if (GameManager.Instance == null) return;
            IdentitySystem.ForceFinish();
        }
    }
}