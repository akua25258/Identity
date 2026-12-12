using System.Collections.Generic;

namespace Identity.Data;

public static class Data
{
    public const string UpdateLogs = "・参加同意せず退室した後、再参加したときにキックできてなかった問題を修正。\n\n・ホスト用の便利機能を実装。\n・ゲームモード「ペアーズ」を実装。";
    
    // プラグイン情報と仮データたち
    public const string Guid = "org.akua25258.amongus.identity";
    public const string Name = "Identity";
    public const string Version = "0.3.1";

    public static readonly string[][] Commands = [
        ["v", "アップデート情報を表示します。"],
        ["g", "現在のモードを表示します。"],
        ["gl", "モードの一覧を表示します。"],
        ["r", "リザルトを表示します。"]
    ];

    public static readonly string[][] GamemodeClassic = [
        ["通常モード", "通常通りのゲームが始まります。\n\nホストは任意のタイミングで廃村ができます。\nリザルトの表示機能が追加されます。"],
        ["ランク戦クラシック (未実装)", "ランク変動ありのゲームが始まります。\n\n勝利に貢献してランクを上げましょう。\n\n廃村はできません。(テスト中のため有効)"],
        ["ペアーズ", "最初の会議で2人組のペアが公開されます。\n\n相方を失うと全員がデバフ効果を受けます。\n\n異なる陣営のペアのときは、\nインポスター陣営の勝利条件が適用されます。"],
        // ["スキンコンテスト", "ランク変動ありのゲームが始まります。\n\n勝利に貢献してランクを上げましょう。\n\n廃村は生存者の投票が必要です。"]
        // ["ゾンビ", "3分間、ゾンビから逃げろ。\n\nゾンビは生存者に近づくと相手が感染する。\nゾンビは移動が遅い。\n\n親ゾンビ（インポスター）は\n移動が速く、視野が少し広い。"],
        // ["だるまさんがころんだ", "クルーはインポスターの前で動かない。\nインポスターは動いたクルーだけをキルする。\n\nバニラ役職をそのまま使えます。"],
        // ["色鬼", "制限時間は10分間。\nタスクを終えると時間が短縮される。\n\nクルーは全員ノイズメーカー。\n\nシェイプは変身した相手だけをキルする。\nそれ以外をキルするとペナルティが付く。"],
    ];

    public static readonly float LobbyTimer = 590f; // default: 590f
    
    public static bool Debug;
    public static bool Enable; // Mod部屋が有効か
    public static bool NormalRoom; // 元々バニラの部屋か
    public static bool InGame;
    public static bool CanEnd = true;
    public static bool CanJoin;
    public static bool KickNonAgree;
    public static readonly HashSet<byte> AllPlayers = new();
    public static readonly HashSet<string> BanPlayers = new();
    public static short Day;
    public static bool IsForceEnded;
    public static EndGameResult? Result;
    public static string? ResultText;
}