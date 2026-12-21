using System.Text;
using Identity.System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace Identity.UI;

public class Overlay : MonoBehaviour
{
    public static Overlay? Instance { get; private set; }
    private static Rect Area { get; set; } = new(20f, 70f, 1000f, 500f);
    private GUIStyle? _style;
    
    private string GetText()
    {
        StringBuilder t = new();

        if (ShipStatus.Instance == null)
        {
            string? list = Data.Data.ResultList;
            if (!string.IsNullOrEmpty(list)) t.AppendLine(list);
        }
        if (Main.Ac?.Get() != null) t.AppendLine($"<color=#0FF>{Main.Ac.Get()}</color>");
        if (LogI.error != null) t.AppendLine($"<color=#F00>{LogI.error}</color>");
        
        return t.ToString().Trim();
    }

    public static void EnsureCreated()
    {
        if (Instance != null) return;
        
        ClassInjector.RegisterTypeInIl2Cpp<Overlay>();
        var obj = new GameObject("IdentityScreenOverlay");
        DontDestroyOnLoad(obj);
        obj.hideFlags = HideFlags.HideAndDontSave;
        Instance = obj.AddComponent<Overlay>();
    }
    
    // public static void DestroyOverlay()
    // {
    //     if (Instance == null) return;
    //     
    //     if (Instance.gameObject != null) Destroy(Instance.gameObject);
    //     Instance = null;
    // }
    //
    // private void OnDestroy()
    // {
    //     if (Instance == this) Instance = null;
    //     _style = null;
    // }

    private void OnGUI()
    {
        _style ??= new GUIStyle(GUI.skin.label)
        {
            fontSize = 18,
            richText = true,
            normal = { textColor = Color.white }
        };

        GUI.Label(Area, GetText(), _style);
    }
}