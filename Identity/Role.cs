using AmongUs.GameOptions;

namespace Identity;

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
                data.Role = p.Data.Role.Role switch
                {
                    RoleTypes.Crewmate => "クルー",
                    RoleTypes.Engineer => "エンジニア",
                    RoleTypes.Scientist => "科学者",
                    RoleTypes.Noisemaker => "ノイズメーカー",
                    RoleTypes.Tracker => "トラッカー",
                    RoleTypes.GuardianAngel => "守護天使",
                    RoleTypes.Impostor => "インポスター",
                    RoleTypes.Shapeshifter => "シェイプシフター",
                    RoleTypes.Phantom => "ファントム",
                    _ => "その他"
                };
            }
        }
    }
}