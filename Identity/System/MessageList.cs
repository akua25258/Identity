using AmongUs.GameOptions;
using Identity.Data;
using Identity.Mode;

namespace Identity.System;

public static class MessageList
{
    public static void Rule(PlayerControl p)
    {
        string text = GameOptionsManager.Instance.CurrentGameOptions.GameMode switch
        {
            GameModes.HideNSeek or GameModes.SeekFools => "鬼希望なし　チェイスなし　ペットあり",
            _ => "なしなしなし 機械類10s　暴言下ネタなし 4抜け廃村"
        };
        
        SendMessage.SendChat(p, text);
    }

    public static void LobbyMessage(PlayerControl p) => SendMessage.SendChat(p, $"この部屋は非公式MOD部屋です!\n望まれない方は部屋移動をお願いします\n\n\n選択中のモード: {Data.Data.GamemodeClassic[Gm.Mode][0]}");
    public static void SendResetMessage(PlayerControl p) => SendMessage.SendChat(p, "BANリストを全てリセット", "これまでに規約に同意せずに退室した\nプレイヤーが再び参加できる状態にしました。");
    public static void ReplyMessage(PlayerControl p) => SendMessage.SendChat(p, "MOD部屋の公開について自動で返信してます。\n\n結論から話しますと問題はあります。\n\nそのため、事前にプレイヤーへ説明するなど、\nバニラ勢に配慮をすることを心がけてます。");
    public static void Rank(PlayerControl p) { if (Json.Load().TryGetValue(p.Puid, out _)) SendMessage.SendChat(p, "ランク戦クラシック", "整備中"); }

    public static void Result(PlayerControl? p = null)
    {
        if (p != null) SendMessage.SendChat(p, "リザルト", Data.Data.ResultText ?? "対戦していないため保存されてません。");
        else SendMessage.SendChat(Data.Data.ResultText ?? "対戦していないため保存されてません。");
    }
}