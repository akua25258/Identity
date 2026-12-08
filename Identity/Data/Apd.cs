using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using BepInEx;

namespace Identity.Data;

[Serializable]
public class Apd
{
    public string Puid { get; set; } = string.Empty;
    public string PlayerName { get; set; } = string.Empty;
    public string Point { get; set; } = "0";
}

public static class Json
{
    private static readonly string FilePath = Path.Combine(Paths.ConfigPath, "Identity_PlayerModData.json");

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    
    public static void Save(Dictionary<string, Apd> playerDataDict)
    {
        try
        {
            string json = JsonSerializer.Serialize(playerDataDict, Options);
            File.WriteAllText(FilePath, json);
            BepInEx.Logging.Logger.CreateLogSource("Identity").LogInfo($"Json形式のデータを保存しました: {FilePath}");
        }
        catch (Exception ex) { BepInEx.Logging.Logger.CreateLogSource("Identity").LogError($"Jsonの保存に失敗しました: {ex.Message}"); }
    }

    public static Dictionary<string, Apd> Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var data = JsonSerializer.Deserialize<Dictionary<string, Apd>>(json, Options);
                if (data != null) return data;
            }
        }
        catch (Exception ex) { BepInEx.Logging.Logger.CreateLogSource("Identity").LogError($"Jsonの読み込みに失敗しました: {ex.Message}"); }

        return new Dictionary<string, Apd>();
    }

    public static void SetData(PlayerControl pc) => SetData(pc, false);
    public static void SetData(PlayerControl pc, bool newCreateUser)
    {
        if (pc == null) return;

        string puid = pc.Puid;
        string name = pc.Data.PlayerName;

        var data = Load();

        if (data.TryGetValue(puid, out var d)) d.PlayerName = name;
        else {
            d = new Apd();
            {
                d.Puid = puid;
                d.PlayerName = name;
                d.Point = "0";
            }
            data[puid] = d;
        }

        Save(data);
    }

    public static List<string> Puid() { return Load().Keys.ToList(); }
}