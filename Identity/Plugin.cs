using System;
using Identity.data;
using Identity.Data;
using Identity.Mode;
using Identity.System;
using InnerNet;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Identity;

using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using TMPro;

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

[BepInPlugin(Data.Data.Guid, Data.Data.Name, Data.Data.Version)]
[BepInProcess("Among Us.exe")]
public class Identity : BasePlugin
{
    private Harmony? _harmony;
    public static Identity? Instance { get; private set; }
    public static TextMeshProUGUI? WatermarkText { get; private set; }

    public override void Load()
    {
        Instance = this;
        Log.LogInfo($"成功。{Data.Data.Name} MODを起動しました。");

        _harmony = new Harmony(Data.Data.Guid);
        _harmony.PatchAll();

        SceneManager.add_sceneLoaded((UnityEngine.Events.UnityAction<Scene, LoadSceneMode>)OnSceneLoaded);
    }
    
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.ExitGame))]
    public static class ExitGameResetPatch
    {
        public static void Postfix()
        {
            Data.Data.InGame = false;
            Data.Data.Enable = false;
            Data.Data.AllPlayers.Clear();
            Pd.GetAllData().Clear();
            SendMessage.Clear();
            GameStartManagerUpdatePatch.timer = Data.Data.LobbyTimer;
            Data.Data.Result = null;
            Data.Data.ResultText = null;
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
            GameStartManagerUpdatePatch.timer = Data.Data.LobbyTimer;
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
        if (Pd.GetData(__instance.PlayerId) == null && Data.Data.AllPlayers.Contains(__instance.PlayerId)) return;
        Main.SendWelcome(__instance);
        if (!__instance.AmOwner) return;
        
        Data.Data.CanJoin = true;
        Data.Data.KickNonAgree = false;
    }
}

[HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat))]
public static class GlobalChatCommandPatch
{
    public static void Postfix(ChatController __instance, PlayerControl sourcePlayer, string chatText) => Command.Send(__instance, sourcePlayer, chatText);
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
        Data.Data.Day++;
        BepInEx.Logging.Logger.CreateLogSource("Identity").LogInfo($"会議フェーズ Day{Data.Data.Day}");
        if (Data.Data.Day == 1)
        {
            string text = Gm.Mode switch
            {
                0 => "通常マッチスタート",
                1 => "【ランクマッチ】\n勝利に",
                _ => string.Empty
            };
            if (text != string.Empty) SendMessage.SendChat(text);
        }
        // foreach (PlayerControl p in PlayerControl.AllPlayerControls)
        // {
        //     DataSystem? d = Pd.GetData(p.PlayerId);
        //     if (d == null) continue;
        // }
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
        Data.Data.Day = 0;
        Data.Data.IsForceEnded = false;
        Data.Data.AllPlayers.Clear();
        foreach (PlayerControl p in PlayerControl.AllPlayerControls) Data.Data.AllPlayers.Add(p.PlayerId);
        Role.UpdateRole();
        Data.Data.InGame = true;
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
public static class OnGameEndPatch
{
    public static void Prefix(AmongUsClient __instance, [HarmonyArgument(0)] EndGameResult? endGameResult)
    {
        if (endGameResult == null) return;
        Data.Data.Result = endGameResult;
        Main.SetResult();
        GameStartManagerUpdatePatch.timer = Data.Data.LobbyTimer;
    }
}

[HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.Update))]
public static class GameStartManagerUpdatePatch
{
    public static float timer;
    
    private static float _delayTimer;
    private static bool _isWaiting;

    public static void Postfix(GameStartManager __instance)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost || __instance.StartButton == null) return;

        timer -= Time.deltaTime;
        string time = TimeSpan.FromSeconds(timer).ToString(@"mm\:ss");
        
        if (timer <= 0f) GameStartManager.Instance.BeginGame();
        else if (timer <= 180f) {
            time = "<color=#F00>" + time + "</color>";
            if (!Data.Data.KickNonAgree)
            {
                foreach (PlayerControl p in PlayerControl.AllPlayerControls) if (!p.AmOwner && !Json.Load().TryGetValue(p.Puid, out _)) Main.KickPlayer(p);
                Data.Data.KickNonAgree = true;
                SendMessage.SendChat("部屋解散まで残り3分になったため、\n規約に同意してない人をキックしました。");
            }
        } else if (timer <= 300f) {
            time = "<color=#FF0>" + time + "</color>";
            if (Data.Data.CanJoin)
            {
                SendMessage.SendChat("部屋解散まで残り5分になったため、\n新規プレイヤーの入室を禁止にしました。");
                foreach (PlayerControl p in PlayerControl.AllPlayerControls) if (!p.AmOwner && Json.Puid().Contains(p.Puid)) MessageList.NoAgree(p);
                Data.Data.CanJoin = false;
            }
        }

        int player = 0;
        string noAgree = string.Empty;
        foreach (PlayerControl pc in PlayerControl.AllPlayerControls)
        {
            player++;
            if (pc.AmOwner) continue;
            if (Json.Puid().Contains(pc.Puid)) continue;
            if (noAgree != string.Empty) noAgree += " | ";
            noAgree += pc.Data.PlayerName;
        }
        
        __instance.StartButton.gameObject.SetActive(true);
        var textComponent = __instance.StartButton.GetComponentInChildren<TextMeshPro>(true);
        __instance.StartButton.enabled = noAgree == string.Empty;
        __instance.StartButton.SetButtonEnableState(noAgree == string.Empty);
        if (textComponent != null)
        {
            if (noAgree == string.Empty) textComponent.text = player >= 4 ? $"ゲームを開始 ({time})" : $"残り{4 - player}人 ({time})";
            else textComponent.text = $"<color=#F00>{noAgree} の同意待ち</color> ({time})";
            // textComponent.ForceMeshUpdate();
        }
        
        if (!_isWaiting) return;

        _delayTimer -= Time.deltaTime;
        if (_delayTimer <= 0)
        {
            _isWaiting = false;

            var hostPlayer = PlayerControl.LocalPlayer;
            string? result = Data.Data.ResultText;
            if (hostPlayer != null && !string.IsNullOrEmpty(result))
            {
                if (result.Length > 100) result = result.Substring(0, 97) + "...";
                SendMessage.SendChat(result);
            }
        }
    }

    public static void StartDelayTimer()
    {
        _delayTimer = 5.0f;
        _isWaiting = true;
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnPlayerJoined))]
public static class PreSpawnKickPatch
{
    public static void Postfix(AmongUsClient __instance, ClientData? data)
    {
        if (__instance == null || !AmongUsClient.Instance.AmHost) return;
        if (data == null || data.Id == __instance.ClientId) return;

        if (!Data.Data.CanJoin || Data.Data.BanPlayers.Contains(data.ProductUserId)) AmongUsClient.Instance.KickPlayer(data.Id, false);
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

        if (!Json.Load().TryGetValue(leftPlayer.Puid, out _)) Data.Data.BanPlayers.Add(leftPlayer.Puid);
        byte playerId = leftPlayer.PlayerId;
        
        DataSystem? pd = Pd.GetData(playerId);
        if (pd == null || !Data.Data.InGame) return;
        pd.Status = 4;
    }
}

[HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
public static class HudStartPatch
{
    // public static void Postfix(HudManager __instance) => Ui.Create(__instance);
}

[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
public static class ForceEndInputPatch
{
    public static void Postfix(HudManager __instance)
    {
        if (AmongUsClient.Instance == null) return;
        // Ui.Update();
        if (!AmongUsClient.Instance.AmHost) return;
        if (Data.Data.Enable)
        {
            Gm.Time += Time.deltaTime;
            SendMessage.Timer(Time.deltaTime);
        }

        bool leftShift = Input.GetKey(KeyCode.LeftShift);
        bool rightShift = Input.GetKey(KeyCode.RightShift);

        if ((Input.GetKeyDown(KeyCode.LeftShift) && rightShift) || (Input.GetKeyDown(KeyCode.RightShift) && leftShift))
        {
            if (GameManager.Instance == null) return;
            Main.ForceFinish();
        }
    }
}