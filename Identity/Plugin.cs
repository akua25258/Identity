using System.Collections.Generic;
using System.Linq;
using System.Text;
using AmongUs.GameOptions;
using Hazel;
using InnerNet;
using UnityEngine.SceneManagement;

namespace Identity;

using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using TMPro;

public static class IdentitySystem
{
    public static void ChangeName()
    {
        string name;
        name = "[MOD部屋主]\n" + Data.OriginalName + "\n";
        PlayerControl.LocalPlayer.RpcSetName(name);
    }

    public static string GetWinner()
    {
        GameOverReason reason = Data.Result.GameOverReason;
        switch (reason)
        {
            case GameOverReason.CrewmatesByVote:
            case GameOverReason.CrewmatesByTask:
            case GameOverReason.CrewmateDisconnect:
            case GameOverReason.HideAndSeek_CrewmatesByTimer:
                return "クルーメイト";
            case GameOverReason.ImpostorsByVote:
            case GameOverReason.ImpostorsByKill:
            case GameOverReason.ImpostorsBySabotage:
            case GameOverReason.ImpostorDisconnect:
            case GameOverReason.HideAndSeek_ImpostorsByKills:
                return "インポスター";
            default:
                return $"不明({reason})";
        }
    }

    public static string GetReason()
    {
        GameOverReason reason = Data.Result.GameOverReason;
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
        var sb = new StringBuilder();
        sb.Clear();
        
        string winner = GetWinner();
        string reason = GetReason();
        
        sb.Append($"{reason}によって{winner}の勝利\n");
        if (GameOptionsManager.Instance.CurrentGameOptions.GameMode == GameModes.HideNSeek)
        {
            string imposter = "";
            HashSet<string> surviver = new();
            foreach (DataSystem d in Pd.GetAllData())
            {
                if (d.Role.Equals("インポスター")) imposter = d.Pc.Data.PlayerName;
                else if (!d.Pc.Data.Disconnected && !d.Pc.Data.IsDead) surviver.Add(d.Pc.Data.PlayerName);
            }

            sb.Append($"鬼: {imposter}");
            sb.Append("\n\n=== 生存者 ===");
            if (surviver.Any()) foreach (string name in surviver) sb.Append($"\n・{name}");
            else sb.Append("\n生存者なし！");
        } else foreach (DataSystem d in Pd.GetAllData()) if (!d.Role.Equals("クルー")) sb.Append($"\n{d.Pc.Data.GetPlayerColorString()}({d.Role})");
        
        Data.ResultText = sb.ToString();
    }

    public static void SendResult(PlayerControl p)
    {
        if (Data.ResultText != null) GlobalChatCommandPatch.SendChat(p, "リザルト", Data.ResultText);
        else GlobalChatCommandPatch.SendChat(p, "リザルト", "リザルトが保存されてません。");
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
        BepInEx.Logging.Logger.CreateLogSource("Identity").LogDebug("参加1");
        if (__instance == null || AmongUsClient.Instance == null) return;
        BepInEx.Logging.Logger.CreateLogSource("Identity").LogDebug("参加2");
        if (DestroyableSingleton<LobbyBehaviour>.Instance == null) return;
        BepInEx.Logging.Logger.CreateLogSource("Identity").LogDebug("参加3");
        byte id = __instance.PlayerId;
        if (Pd.GetData(id) != null && !Data.AllPlayers.Contains(id)) return;
        BepInEx.Logging.Logger.CreateLogSource("Identity").LogDebug("参加4");
        
        Pd.AddData(__instance);
        __instance.RpcSendChat($"【入室】{__instance.Data.PlayerName} ({__instance.Data.PlayerLevel}レベル)");

        if (Data.AllPlayers.Contains(id))
        {
            IdentitySystem.SendResult(__instance);
            Data.AllPlayers.Remove(id);
            return;
        }
        
        if (!__instance.AmOwner)
        {
            GlobalChatCommandPatch.SendChat(__instance, "Identity Mod", "この部屋はMOD部屋(いわゆる改造)です。\n改造を望まない方はお手数ですが別の部屋に移動してください。\n\n/help を実行するとコマンドリストが表示されます。");
            return;
        }

        if (Data.Enable) return;
        Data.OriginalName = __instance.Data.PlayerName;
        
        string roomCode = GameCode.IntToGameName(AmongUsClient.Instance.GameId);
        if (roomCode == null) return;

        var hud = DestroyableSingleton<HudManager>.Instance;
        if (hud != null && hud.Chat != null)
        {
            hud.Chat.gameObject.SetActive(true);
            __instance.Data.PlayerName =
                $"<size=5><color=#F00>Identity Mod</color></size><br><color=#F55>v{Data.Version}</color><size=5><br></size><color=#0FF>このMODはakua25258が作成しました。</color></size><br><color=#FF0>詳細は /help コマンドを実行してください。</color><br><br><size=2.5><color=#0F0>ルームコード:</size><br><size=5>{roomCode}</color></size>";
            hud.Chat.AddChat(__instance, "");
            __instance.Data.PlayerName = "";
            Data.Enable = true;
        }
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.ExitGame))]
public static class ExitGameResetPatch
{
    public static void Postfix()
    {
        Data.Enable = false;
    }
}

[HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat))]
public static class GlobalChatCommandPatch
{
    public static void Postfix(ChatController __instance, PlayerControl sourcePlayer, string chatText)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
        if (sourcePlayer == null || string.IsNullOrWhiteSpace(chatText)) return;

        if (chatText.Trim().Equals("/", System.StringComparison.OrdinalIgnoreCase) || chatText.Trim().Equals("/help", System.StringComparison.OrdinalIgnoreCase)) {
            string result = "/" + string.Join("\n/", Data.Commands.Select(row => string.Join(" : ", row)));
            SendChat(sourcePlayer, "コマンド一覧", result);
        } else if (chatText.Trim().Equals("/result", System.StringComparison.OrdinalIgnoreCase)) {
            IdentitySystem.SendResult(sourcePlayer);
        } else if (chatText.Trim().Equals("/i", System.StringComparison.OrdinalIgnoreCase)) {
            string result = "/i " + string.Join("\n/i ", Data.IdentityList.Select(row => string.Join(" : ", row)));
            SendChat(sourcePlayer, "人格一覧", result);
        } else {
            string? id = null;
            for (int i = 0; i < Data.IdentityList.Length; i++)
            {
                if (chatText.Trim().Equals($"/i {Data.IdentityList[i][0]}", System.StringComparison.OrdinalIgnoreCase))
                {
                    id = Data.IdentityList[i][0];
                    break;
                }
            }
            if (id != null) SendChat(sourcePlayer, "人格変更に成功", $"人格「{id}」に変更しました。");
        }
    }

    public static void SendChat(PlayerControl targetPlayer, string senderName, string message)
    {
        var hostPlayer = PlayerControl.LocalPlayer;
        if (hostPlayer == null || hostPlayer.Data == null || targetPlayer == null) return;
        
        if (targetPlayer.AmOwner)
        {
            string orig = hostPlayer.Data.PlayerName;
            hostPlayer.Data.PlayerName = $"<size=2.5><color=#0FF>{senderName}</color></size>";
            DestroyableSingleton<HudManager>.Instance?.Chat?.AddChat(hostPlayer, $"<br>{message}");
            hostPlayer.Data.PlayerName = orig;
            return;
        }
        
        string text = $"【== {senderName} ==】\n{message}";
        
        if (text.Length > 100) text = text.Substring(0, 97) + "...";
        
        int targetClientId = targetPlayer.OwnerId;

        MessageWriter writer = AmongUsClient.Instance.StartRpcImmediately(
            hostPlayer.NetId,
            (byte)RpcCalls.SendChat,
            SendOption.Reliable,
            targetClientId
        );
        writer.Write(text);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }
}

[HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.OnDestroy))]
public static class IntroCutsceneEndPatch
{
    public static void Postfix()
    {
        Data.AllPlayers.Clear();
        foreach (PlayerControl p in PlayerControl.AllPlayerControls) Data.AllPlayers.Add(p.PlayerId);
        Role.UpdateRole();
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
    public static void Postfix(GameStartManager __instance)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost || __instance.StartButton == null) return;
        __instance.StartButton.gameObject.SetActive(true);
        __instance.StartButton.enabled = true;
        __instance.StartButton.SetButtonEnableState(true);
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