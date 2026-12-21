using Identity.System;

namespace Identity.AntiCheat;

public class Ac
{
    private string? _log;
    
    public Ac()
    {
        SendMessage.SendChat(PlayerControl.LocalPlayer, "アンチチート有効化", "現在の部屋でアンチチートを有効化しました。\n\n注意: この機能は試験的です。\n予期しないエラーが発生する場合があります。");
    }

    public void Clear() => _log = "";
    public string? Get() { return _log; }
    private void Send(string t) => _log += "\n" + t;

    public void Add(int id, string data = "")
    {
        string t = id switch
        {
            -256 => "デバッグ用-256",
            0 => $"HaSモード中にサボタージュが実行された: {data}",
            _ => $"IDが不明: {id}"
        };
        Send(t);
    }
}