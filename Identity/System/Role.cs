using AmongUs.GameOptions;
using Identity.data;

namespace Identity.System;

public static class Role
{
    public static void UpdateRole()
    {
        Pd.GetAllData().Clear();
        foreach (var p in PlayerControl.AllPlayerControls)
        {
            if (p == null || p.Data == null) continue;

            Pd.AddData(p);
            DataSystem? data = Pd.GetData(p.PlayerId);

            if (data != null)
            {
                switch (p.Data.Role.Role)
                {
                    case RoleTypes.Crewmate:
                    case RoleTypes.Engineer:
                    case RoleTypes.Scientist:
                    case RoleTypes.Noisemaker:
                    case RoleTypes.Tracker:
                    case RoleTypes.GuardianAngel:
                        data.Team = 0;
                        break;
                    case RoleTypes.Impostor:
                    case RoleTypes.Shapeshifter:
                    case RoleTypes.Phantom:
                    case RoleTypes.Viper:
                        data.Team = 1;
                        break;
                }
                
                data.Role = p.Data.Role.Role switch
                {
                    RoleTypes.Crewmate => "クルー",
                    RoleTypes.Impostor => "インポスター",
                    RoleTypes.Scientist => "科学者",
                    RoleTypes.Engineer => "エンジニア",
                    RoleTypes.GuardianAngel => "守護天使",
                    RoleTypes.Shapeshifter => "シェイプシフター",
                    RoleTypes.CrewmateGhost => "白ゴースト",
                    RoleTypes.ImpostorGhost => "黒ゴースト",
                    RoleTypes.Noisemaker => "ノイズメーカー",
                    RoleTypes.Phantom => "ファントム",
                    RoleTypes.Tracker => "トラッカー",
                    RoleTypes.Detective => "探偵",
                    RoleTypes.Viper => "バイパー",
                    RoleTypes.Judge => "ジャッジ",
                    RoleTypes.SpiritGuide => "インフルエンサー",
                    _ => "その他"
                };
            }
        }
    }
}