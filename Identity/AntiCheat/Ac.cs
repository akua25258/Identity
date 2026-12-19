using Identity.System;

namespace Identity.AntiCheat;

public class Ac
{
    private string _log;
    
    public Ac()
    {
        _log = "<color=#0FF>";
        SendMessage.SendChat(PlayerControl.LocalPlayer, "アンチチート有効化", "現在の部屋でアンチチートを有効化しました。\n\n注意: この機能は試験的です。\n予期しないエラーが発生する場合があります。");
    }

    public void Clear() => _log = "<color=#0FF>";
    private string Get() { return _log; }
    private void Send(string t) => _log += "<br>" + t;

    public void Add(int id, string data = "")
    {
        string t = id switch
        {
            0 => "HaSモード中にサボタージュが実行された",
            _ => $"IDが不明: {id}"
        };
        Send(t);
    }
}