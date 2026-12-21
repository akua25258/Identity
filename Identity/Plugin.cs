using System;
using AmongUs.GameOptions;
using Identity.data;
using Identity.Data;
using Identity.Mode;
using Identity.Other;
using Identity.System;
using Identity.UI;
using InnerNet;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Identity;

using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using TMPro;

[BepInPlugin(Data.Data.Guid, Data.Data.Name, Data.Data.Version)]
[BepInProcess("Among Us.exe")]
public class Identity : BasePlugin
{
    private Harmony? _harmony;
    public static Identity? Instance { get; private set; }

    public override void Load()
    {
        Instance = this;
        BepInEx.Logging.Logger.CreateLogSource("Identity").LogInfo($"成功。{Data.Data.Name} MODを起動しました。");

        _harmony = new Harmony(Data.Data.Guid);
        _harmony.PatchAll();

        SceneManager.add_sceneLoaded((UnityEngine.Events.UnityAction<Scene, LoadSceneMode>)OnSceneLoaded);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BepInEx.Logging.Logger.CreateLogSource("Identity").LogInfo($"シーンが切り替わりました: {scene.name}");
        if (scene.name == "MainMenu" || scene.name == "OnlineGame" || scene.name.Contains("Game"))
        {
        }
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.Awake))]
public static class AmongUsClientAwakePatch
{
    public static void Postfix(AmongUsClient __instance)
    {
        ModManager.Instance.ShowModStamp();
        Overlay.EnsureCreated();
        GameStartManagerUpdatePatch.timer = Data.Data.LobbyTimer;
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.ExitGame))]
public static class ExitGameResetPatch
{
    public static void Postfix()
    { 
        // Overlay.DestroyOverlay();
        Data.Data.Debug = false;
        Main.Ac = null;
        Data.Data.InGame = false;
        Data.Data.Enable = false;
        Data.Data.NormalRoom = false;
        Data.Data.AllPlayers.Clear();
        Pd.GetAllData().Clear();
        SendMessage.Clear();
        Gm.Mode = 0;
        Data.Data.Day = 0;
        GameStartManagerUpdatePatch.timer = Data.Data.LobbyTimer;
        Data.Data.Result = null;
        Data.Data.ResultText = null;
        Data.Data.ResultList = null;
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.SetName))]
public static class PlayerSetNameChatPatch
{
    public static void Postfix(PlayerControl __instance)
    {
        if (__instance == null || AmongUsClient.Instance == null) return;
        if (DestroyableSingleton<LobbyBehaviour>.Instance == null) return;
        if (Pd.GetData(__instance.PlayerId) == null && Data.Data.AllPlayers.Contains(__instance.Puid)) return;
        Main.SendWelcome(__instance);
        
        if (!__instance.AmOwner) return;
        Data.Data.CanJoin = true;
        
        if (!AmongUsClient.Instance.AmHost)
        {
            Data.Data.NormalRoom = true;
            return;
        } if (Data.Data.NormalRoom) return;
        
        Data.Data.Enable = true;
    }
}

[HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat))]
public static class GlobalChatCommandPatch
{
    public static void Postfix(ChatController __instance, PlayerControl sourcePlayer, string chatText)
    {
        if (!Data.Data.Enable || AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
        if (sourcePlayer == null || string.IsNullOrWhiteSpace(chatText)) return;
        Command.Send(sourcePlayer, chatText);
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.MurderPlayer))]
public static class MurderPlayerPatch
{
    public static void Postfix(PlayerControl __instance, [HarmonyArgument(0)] PlayerControl target)
    {
        if (__instance == null || target == null) return;

        byte id = target.PlayerId;
        DataSystem? v = Pd.GetData(id);
        
        if (v is { Status: 1 }) v.Status = 2;

        if (!Data.Data.Enable || AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
        Pairs.PairDebuff(id);
    }
}

[HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
public static class OnMeeting
{
    public static void Postfix(MeetingHud __instance)
    {
        Data.Data.Day++;
        // Data.Data.Log.LogInfo($"会議フェーズ Day {Data.Data.Day}");
        if (Data.Data.Day == 1) Gm.SendModeMessage();
    }
}

[HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Update))]
public static class MeetingHudPatch
{
    public static void Postfix(MeetingHud __instance)
    {
        if (__instance == null || __instance.playerStates == null) return;
        var cam = Camera.main;
        if (cam == null) return;
        Vector2 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        
        Memo.Update();
        bool boolean = false;
        
        foreach (var d in __instance.playerStates)
        {
            if (d == null || d.NameText == null) continue;
            PlayerName.SetMeetingTurn(d);
            
            var pos = d.GetComponent<Collider2D>() ?? d.GetComponentInChildren<Collider2D>();
            if (!boolean && pos != null && pos.OverlapPoint(mousePos))
            {
                Memo.Select = d.PlayerId.Value;
                boolean = true;
            }
        }

        if (!boolean) Memo.Select = null;
    }
}

[HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.OnDestroy))]
public static class MeetingHudClosePatch
{
    public static void Postfix() => Memo.Select = null;
}

[HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.OnDestroy))]
public static class IntroCutsceneEndPatch
{
    public static void Postfix()
    {
        Main.Ac?.Clear();
        Data.Data.Day = 0;
        Data.Data.IsForceEnded = false;
        Data.Data.AllPlayers.Clear();
        Pd.GetAllData().Clear();
        foreach (PlayerControl p in PlayerControl.AllPlayerControls)
        {
            Json.SetData(p, true);
            Pd.AddData(p);
            Data.Data.AllPlayers.Add(p.Puid);
        }
        Role.UpdateRole();
        if (Data.Data.Enable) Gm.Start();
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

        if (!Data.Data.Enable) return;
        
        IGameOptions? opt = GameOptionsManager.Instance?.CurrentGameOptions;
        if (opt == null) return;
        
        opt.SetFloat(FloatOptionNames.PlayerSpeedMod, Gm.BaseSpeed);
        opt.SetFloat(FloatOptionNames.ImpostorLightMod, Gm.BaseCrewVision);
        opt.SetFloat(FloatOptionNames.CrewLightMod, Gm.BaseImpVision);
        
        LogicOptions? logicOptions = GameManager.Instance?.LogicOptions;
        logicOptions?.SyncOptions();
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
        
        if (Data.Data.Wait > 0) Data.Data.Wait -= Time.deltaTime;
        
        int player = PlayerControl.AllPlayerControls.Count;
        bool canStart = Data.Data.Enable && Data.Data.Wait <= 0 || !Data.Data.Enable && player >= 4;
        
        __instance.StartButton.gameObject.SetActive(true);
        var textComponent = __instance.StartButton.GetComponentInChildren<TextMeshPro>(true);
        __instance.StartButton.enabled = canStart;
        __instance.StartButton.SetButtonEnableState(canStart);
        if (textComponent != null)
        {
            if (!Data.Data.Enable) textComponent.text = "ノーマルモード";
            else if (canStart)
            {
                if (Input.GetKey(KeyCode.LeftShift)) textComponent.text = $"<color=#990>今すぐスタート</color> ({time})";
                else if (Data.Data.Debug) textComponent.text = $"<color=#090>デバッグモード有効</color> ({time})";
                else textComponent.text = player >= 4 ? $"ゲームを開始 ({time})" : $"残り{4 - player}人 ({time})";
            }
            else textComponent.text = $"<color=#F00>{(int) Data.Data.Wait + 1} 秒間は制限されます</color> ({time})";
        }

        if (!Data.Data.Enable) return;
        
        if (timer <= 0f) GameStartManager.Instance.BeginGame();
        else if (timer <= 120f) {
            if (Data.Data.CanJoin)
            {
                Data.Data.CanJoin = false;
                SendMessage.SendChat("部屋解散まで残り2分になったため、\n新規プレイヤーの入室を禁止にしました。");
            }
        }
        
        if (!_isWaiting) return;
        _delayTimer -= Time.deltaTime;
        if (_delayTimer <= 0)
        {
            _isWaiting = false;
            MessageList.Result();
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
        if (!Data.Data.Enable || __instance == null || !AmongUsClient.Instance.AmHost) return;
        if (data == null || data.Id == __instance.ClientId) return;
        if (!Data.Data.CanJoin || Data.Data.BanPlayers.Contains(data.ProductUserId))
        {
            AmongUsClient.Instance.KickPlayer(data.Id, false);
            return;
        }
        
        if (!Data.Data.AllPlayers.Contains(data.ProductUserId)) Data.Data.Wait = 20f;
    }
}

[HarmonyPatch(typeof(LogicGameFlowNormal), nameof(LogicGameFlowNormal.CheckEndCriteria))]
public static class DisableVanillaEndGameNormalPatch
{
    public static bool Prefix() { return !Data.Data.Debug && Data.Data.CanEnd; }
}

[HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.BeginGame))]
public static class GameStartManagerBeginGamePatch
{
    public static bool Prefix(GameStartManager __instance)
    {
        if (Data.Data.Enable && AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost && Input.GetKey(KeyCode.LeftShift))
        {
            AmongUsClient.Instance.StartGame();
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.Exiled))]
public static class PlayerExiledPatch
{
    public static void Postfix(PlayerControl __instance)
    {
        if (__instance == null || __instance.Data == null) return;

        byte id = __instance.PlayerId;
        
        DataSystem? pd = Pd.GetData(id);
        if (pd == null) return;
        if (pd.Status == 1) pd.Status = 3;
    }
}

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnPlayerLeft))]
public static class OnPlayerLeftPatch
{
    public static void Postfix(AmongUsClient __instance, [HarmonyArgument(0)] ClientData? data, [HarmonyArgument(1)] DisconnectReasons reason)
    {
        if (data == null || data.Character == null) return;
        
        PlayerControl leftPlayer = data.Character;
        byte id = leftPlayer.PlayerId;
        DataSystem? pd = Pd.GetData(id);
        if (pd == null) return;
        if (pd.Status == 1) pd.Status = 4;
        
        if (!Data.Data.Enable) return;

        if (!Json.Load().TryGetValue(leftPlayer.Puid, out _)) Data.Data.BanPlayers.Add(leftPlayer.Puid);
        Pairs.PairDebuff(id);
    }
}

// [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
// public static class HudStartPatch
// {
//     public static void Postfix(HudManager __instance) => Overlay.EnsureCreated();
// }

[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
public static class ForceEndInputPatch
{
    public static void Postfix(HudManager __instance)
    {
        if (AmongUsClient.Instance == null) return;

        Task.Set(__instance);

        if (!Data.Data.Enable || !AmongUsClient.Instance.AmHost) return;
        if (Data.Data.Enable)
        {
            Gm.Time += Time.deltaTime;
            SendMessage.Timer(Time.deltaTime);
        }

        bool leftShift = Input.GetKey(KeyCode.LeftShift);
        bool rightShift = Input.GetKey(KeyCode.RightShift);

        if (Data.Data.Debug && !leftShift && Input.GetKeyDown(KeyCode.RightShift))
        {
            var ship = ShipStatus.Instance;
            if (ship != null && Sabotage.GetAmount(SystemTypes.Comms, out byte amo))
            {
                BepInEx.Logging.Logger.CreateLogSource("Identity").LogWarning("DEBUG: サボタージュ発動");
                ship.RpcUpdateSystem(SystemTypes.Comms, amo);
            }
            
            Main.Ac?.Add(-256);

            DataSystem? d = Pd.GetData(PlayerControl.LocalPlayer.PlayerId);
            if (d == null) return;
            d.Status = d.Status == 1 ? (byte)0 : (byte)1;
            return;
        }

        if ((Input.GetKeyDown(KeyCode.LeftShift) && rightShift) || (Input.GetKeyDown(KeyCode.RightShift) && leftShift))
        {
            if (GameManager.Instance == null) return;
            Main.ForceFinish();
        }
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.FixedUpdate))]
public static class LocalNamePlatePatch
{
    public static void Postfix(PlayerControl __instance)
    {
        if (__instance == null || __instance.Data == null || __instance.Data.Disconnected) return;
        PlayerName.SetTaskTurn(__instance);
        
        if (!__instance.AmOwner) return;
        if (__instance == null) return;
        
        var collider = __instance.GetComponent<Collider2D>();
        if (collider != null) collider.enabled = !(ShipStatus.Instance == null && Input.GetKey(KeyCode.LeftControl));
    }
}

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.RpcUpdateSystem))]
public static class ShipStatusRpcUpdateSystemPatch
{
    public static void Postfix(ShipStatus __instance, SystemTypes systemType, byte amount)
    {
        if (__instance == null) return;
        if (!Sabotage.GetTypes.Equals(systemType)) return;
        GameModes mode = GameOptionsManager.Instance.CurrentGameOptions.GameMode;

        if (AmongUsClient.Instance.AmHost && Sabotage.GetAmount(systemType, out byte amo))
        {
            int index = Array.IndexOf(Sabotage.GetTypes, systemType);
            Sabotage.IsActive[index] = !Sabotage.IsActive[index];
            
            if (Data.Data.Debug || mode is GameModes.HideNSeek or GameModes.SeekFools)
            {
                if (!Sabotage.IsActive[index]) return;
                __instance.RpcUpdateSystem(systemType, amo);
                Main.Ac?.Add(0, systemType.ToString());
            } else {
                string status = Sabotage.IsActive[index] ? "【有効】" : "【無効】";
                BepInEx.Logging.Logger.CreateLogSource("Identity").LogInfo($"{status}{systemType}: {amount}");
            }
        }
    }
}