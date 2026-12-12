using System.Collections.Generic;
using AmongUs.GameOptions;
using Identity.Data;
using Identity.System;
using Random = System.Random;

namespace Identity.Mode;

public static class Gm
{
    public static int Mode;
    public static float Time;
    
    private static readonly Random Rdm = new();
    
    public static float BaseSpeed = 1.0f;
    public static float BaseCrewVision = 1.0f;
    public static float BaseImpVision = 1.0f;
    
    public static void SendModeMessage()
    {
        if (!AmongUsClient.Instance.AmHost) return;
        
        string text = Mode switch
        {
            1 => $"勝利に貢献してポイントを獲得しよう。\n\n【上位ランキング】{Rank.Ranking()}",
            2 => $"今回のペアはこちら\n{Pairs.PairList(false)}",
            _ => string.Empty
        };
        
        if (text != string.Empty) SendMessage.SendChat($"【{Data.Data.GamemodeClassic[Mode][0]}】\n" + text);
    }

    public static void Start()
    {
        IGameOptions? opti = GameOptionsManager.Instance?.CurrentGameOptions;
        if (opti == null) return;
        
        BaseSpeed = opti.GetFloat(FloatOptionNames.PlayerSpeedMod);
        BaseCrewVision = opti.GetFloat(FloatOptionNames.CrewLightMod);
        BaseImpVision = opti.GetFloat(FloatOptionNames.ImpostorLightMod);
        
        Il2CppSystem.Collections.Generic.List<PlayerControl> pc = PlayerControl.AllPlayerControls;
        
        if (Mode == 2) {
            Data.Data.CanEnd = true;
            Pairs.Pair.Clear();
            Pairs.BreakHeart = 0;
            
            List<byte> activeIds = new();
            for (int i = 0; i < pc.Count; i++)
            {
                PlayerControl p = pc[i];
                if (p != null && p.Data != null && !p.Data.Disconnected) activeIds.Add(p.PlayerId);
            }
            byte[] players = activeIds.ToArray();
            
            for (int i = players.Length - 1; i > 0; i--)
            {
                int j = Rdm.Next(i + 1);
                (players[i], players[j]) = (players[j], players[i]);
            }
            
            for (int i = 0; i < players.Length; i += 2)
            {
                if (i + 1 < players.Length) Pairs.Pair.Add(new[] { players[i], players[i + 1] });
                else Pairs.Pair.Add(new[] { players[i] });
            }
            
            if (Data.Data.Debug) BepInEx.Logging.Logger.CreateLogSource("Identity").LogWarning($"ペアリスト: {Pairs.PairList(false)}");
        } else Data.Data.CanEnd = true;
    }
}