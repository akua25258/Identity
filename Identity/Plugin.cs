using UnityEngine;
using UnityEngine.SceneManagement;

namespace Identity;

using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using TMPro;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;

public static class IdentitySystem
{
    public static string GetText()
    {
        var text = $"Identity Mod v{Data.Version}";
        
        if (AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost)
        {
            text += " [HOST MODE]";
            if (AmongUsClient.Instance.IsInGame) text += "<color=#F00><br>IN GAME";
            else text += "<br>▶ロビーの情報<br>あああああ";
        }

        BepInEx.Logging.Logger.CreateLogSource("Identity").LogDebug($"テキストを渡しました。 {text}");
        return text;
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
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { Log.LogInfo($"シーンが切り替わりました: {scene.name}"); if (WatermarkText == null || WatermarkText.gameObject == null) CreateWatermark(); }
    
    private static void CreateWatermark()
    {
        try {
            Canvas targetCanvas = null;
            foreach (var canvas in Object.FindObjectsOfType<Canvas>())
            {
                if (canvas.renderMode == RenderMode.ScreenSpaceCamera || canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    targetCanvas = canvas;
                    break;
                }
            }

            if (targetCanvas == null)
            {
                BepInEx.Logging.Logger.CreateLogSource("Identity").LogError($"キャンバスが見つかりませんでした。");
                return;
            }

            GameObject textObj = new GameObject("IdentityModWatermark");
            textObj.transform.SetParent(targetCanvas.transform, false);
            Object.DontDestroyOnLoad(textObj);
            
            var rawComponent = textObj.AddComponent(Il2CppType.Of<TextMeshProUGUI>());
            WatermarkText = rawComponent.Cast<TextMeshProUGUI>();
            
            var existingText = Object.FindObjectOfType<TextMeshProUGUI>();
            if (existingText != null && existingText.font != null) WatermarkText.font = existingText.font;
            else {
                BepInEx.Logging.Logger.CreateLogSource("Identity").LogError($"フォントが見つかりませんでした。");
                return;
            }
            
            WatermarkText.text = IdentitySystem.GetText();
            WatermarkText.fontSize = 8; 
            WatermarkText.color = Color.cyan;
            WatermarkText.alignment = TextAlignmentOptions.TopLeft;
            
            RectTransform rectTransform = textObj.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(1f, 1f);
            rectTransform.anchorMax = new Vector2(1f, 1f);
            rectTransform.pivot = new Vector2(1f, 1f);
            rectTransform.anchoredPosition = new Vector2(-20f, -20f);
            rectTransform.sizeDelta = new Vector2(300f, 120f);
            BepInEx.Logging.Logger.CreateLogSource("Identity").LogInfo("ウォーターマークの生成に成功しました。");
        } catch (System.Exception ex) { BepInEx.Logging.Logger.CreateLogSource("Identity").LogError($"ウォーターマーク生成エラー: {ex.Message}"); }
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

[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
public static class HudManagerUpdatePatch
{
    public static void Postfix(HudManager __instance)
    {
        if (Identity.WatermarkText != null && Identity.WatermarkText.gameObject != null)
            Identity.WatermarkText.text = IdentitySystem.GetText();
    }
}