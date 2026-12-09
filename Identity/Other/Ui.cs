using TMPro;
using UnityEngine;

namespace Identity;

public static class Ui
{
    private static TextMeshPro? _text;

    public static void Create(HudManager hudManager)
    {
        if (hudManager == null || hudManager.transform == null) return;
        if (_text != null) return;

        GameObject textObj = new GameObject("CustomOverlayText");
        textObj.transform.SetParent(hudManager.transform, false);
        textObj.layer = LayerMask.NameToLayer("UI");
        
        _text = textObj.AddComponent<TextMeshPro>();

        if (hudManager.TaskPanel != null && hudManager.TaskPanel.taskText != null)
        {
            _text.font = hudManager.TaskPanel.taskText.font;
            _text.fontSharedMaterial = hudManager.TaskPanel.taskText.fontSharedMaterial;
            BepInEx.Logging.Logger.CreateLogSource("Identity").LogInfo("フォントを読み込めました。");
        } else BepInEx.Logging.Logger.CreateLogSource("Identity").LogWarning("フォントを読み込めませんでした。");

        _text.fontSize = 1.3f;
        _text.color = Color.white;
        _text.alignment = TextAlignmentOptions.TopLeft;
        _text.sortingOrder = 30000;

        textObj.transform.localPosition = new Vector3(0f, 0f, 5f);
    }

    public static void Update()
    {
        if (_text != null) _text.text = "TEST 123";
        else BepInEx.Logging.Logger.CreateLogSource("Identity").LogWarning("テキストボックスが存在しません。");
    }
}