using System.Collections.Generic;

namespace Identity;

public static class Data
{
    // プラグイン情報と仮データたち
    public const string Guid = "org.akua25258.amongus.identity";
    public const string Name = "Identity";
    public const string Version = "0.0.1";

    public static readonly string[][] Commands = [
        ["help", "このヘルプを表示します。"],
        ["result", "リザルトを表示します。"],
        ["i (名前)", "人格を設定します。(テスト)"],
    ];
    
    public static readonly string[][] IdentityList = [
        ["エンジニア", "テキスト111"],
        ["研究者", "テキスト222"],
        ["ねこおおお", "テキスト333"],
    ];

    public static bool Enable;
    public static string OriginalName = "";
    public static readonly HashSet<byte> AllPlayers = new();
    public static EndGameResult? Result;
    public static string? ResultText;
}