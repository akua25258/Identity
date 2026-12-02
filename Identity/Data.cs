using System.Collections.Generic;

namespace Identity;

public static class Data
{
    // プラグイン情報と仮データたち
    public const string Guid = "org.akua25258.amongus.identity";
    public const string Name = "Identity";
    public const string Version = "0.1.0";

    public static readonly string[][] Commands = [
        ["help(/)", "このヘルプを表示します。"],
        ["/g", "現在のモードの情報を表示します。"],
        ["/gl", "全モードの一覧を表示します。"],
        ["result(/r)", "リザルトを表示します。"],
        ["finish(/end)", "廃村にします。（ホスト限定）"]
    ];

    public static readonly string[][] Gamemode = [
        ["通常モード", "通常通りのゲームが始まります。\n\nリザルトの表示機能が追加されます。"],
        ["ゾンビ", "3分間、ゾンビから逃げろ。\n\nゾンビは生存者に近づくと相手が感染する。\nゾンビは移動が遅い。\n\n親ゾンビ（インポスター）は\n移動が速く、視野が少し広い。"],
        ["だるまさんがころんだ", "クルーはタスク完了が目標。\nインポスターはクルーの全滅が目標。\n\nインポスターは動いたクルーだけをキルする。\n\nバニラ役職をそのまま使えます。"],
        ["バトロワ", "トラッキングをして相手を倒せ。\n\n脱落者は移動が速くなる。\n\n全員がトラッカーになります。"],
        ["色鬼", "制限時間は10分間。\nタスクを終えると時間が短縮される。\n\nクルーは全員ノイズメーカー。\n\nシェイプは変身した相手だけをキルする。\nそれ以外をキルするとペナルティが付く。"]
    ];
    
    public static bool Enable;
    public static bool InGame;
    public static string OriginalName = "";
    public static byte Mode;
    public static readonly HashSet<byte> AllPlayers = new();
    public static short Day;
    public static bool IsForceEnded;
    public static EndGameResult? Result;
    public static string? ResultText;
}