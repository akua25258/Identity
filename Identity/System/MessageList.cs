using Identity.Data;
using Identity.Mode;

namespace Identity.System;

public static class MessageList
{
    public static void WarningMessage(PlayerControl p) => SendMessage.SendChat(p, "", "この部屋は非公式MOD部屋です。\n望まれない方は他への移動をお願いします。\n\nMod部屋を公開するにあたり、同意確認を行ってます。\n同意するならチャットを送信してください。");
    public static void AgreeMessage(PlayerControl p) => SendMessage.SendChat(p, "参加の同意を確認しました", "/ でコマンドリストを表示します。\n\n警告: このMODは動作が不安定です。\nまれにホストが落ちる場合があります。");
    public static void LobbyMessage(PlayerControl p) => SendMessage.SendChat(p, "Identity Mod！", $"おかえりなさい！データを読み込みました！\n\nランク戦クラシック: {Data.Rank.GetRank(p)}位\n\n選択中のゲームモード: {Data.Data.GamemodeClassic[Gm.Mode][0]}");
    public static void SendResetMessage(PlayerControl p) => SendMessage.SendChat(p, "BANリストを全てリセット", "これまでに規約に同意せずに退室した\nプレイヤーが再び参加できる状態にしました。");
    public static void ReplyMessage(PlayerControl p) => SendMessage.SendChat(p, "", "MOD部屋の公開について自動で返信してます。\n\n結論から話しますと問題はあります。\n\nそのため、事前にプレイヤーへ説明するなど、\nバニラ勢に配慮をすることを心がけてます。");
    public static void Rule(PlayerControl p) => SendMessage.SendChat(p, "", "なしなしなし 機械類10s　暴言下ネタなし 4抜け廃村");
    public static void Rank(PlayerControl p) { if (Json.Load().TryGetValue(p.Puid, out var d)) SendMessage.SendChat(p, "ランク戦クラシック", "整備中"); }

    public static void Result(PlayerControl? p = null)
    {
        if (p != null) SendMessage.SendChat(p, "リザルト", Data.Data.ResultText ?? "対戦していないため保存されてません。");
        else SendMessage.SendChat(Data.Data.ResultText ?? "対戦していないため保存されてません。");
    }
}