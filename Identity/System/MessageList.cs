using Identity.Data;
using Identity.Mode;

namespace Identity.System;

public static class MessageList
{
    public static void Result(PlayerControl p) => SendMessage.SendChat(p, "", Data.Data.ResultText ?? "リザルトが保存されてません。");
    public static void WarningMessage(PlayerControl p) => SendMessage.SendChat(p, "", "この部屋は非公式MOD部屋です。\n望まない方は別の部屋への移動をお願いします。\n\n利用規約のメッセージが表示されます。\n同意されない方はご利用ができません。");
    public static void ToS(PlayerControl p) => SendMessage.SendChat(p, "利用規約", "\nホストは以下のデータを収集します。\n・アカウント固有のID（PUID）\n・プレイヤー名\n\nデータの削除はできません。\n同意するなら適当にチャットを送信してください。");
    public static void NoAgree(PlayerControl p) => SendMessage.SendChat(p, "", "【利用規約の同意が未完了】\nホストが要求している情報は\n「アカウントの固有ID」と「プレイヤー名」\nの 2つだけ です。\n\n同意するなら適当にチャットを送信してください。");
    public static void AgreeMessage(PlayerControl p) => SendMessage.SendChat(p, "利用規約への同意を確認しました", "/help でコマンドリストを表示します。\n\n警告: このMODは動作が不安定です。\n急にホストが落ちる場合があります。");
    public static void LobbyMessage(PlayerControl p) => SendMessage.SendChat(p, "Identity Mod", $"ランク戦クラシック: {Json.Load()[p.Puid].Point} ポイント ({Data.Rank.GetRank(p)}位)\n\n現在のモード: {Data.Data.GamemodeClassic[Gm.Mode][0]}");
    public static void SendResetMessage(PlayerControl p) => SendMessage.SendChat(p, "BANリストを全てリセット", "これまでに規約に同意せずに退室した\nプレイヤーが再び参加できる状態にしました。");
    public static void ReplyMessage(PlayerControl p) => SendMessage.SendChat(p, "", "MODを公開するのは大丈夫かという質問に対して自動で返信してます。\n結論から話しますと問題はあります。\nそのため、事前に新規プレイヤーに説明するなど、バニラ勢に最大限の配慮をすることを心がけます。");

    public static void Rank(PlayerControl p) { if (Json.Load().TryGetValue(p.Puid, out var d)) SendMessage.SendChat(p, "ランク戦クラシック", $"{d.Point} ポイント ({Data.Rank.GetRank(p)}位)\n{Data.Rank.Ranking()}"); }
}