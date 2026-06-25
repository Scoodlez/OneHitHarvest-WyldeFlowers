using HarmonyLib;
using Il2Cpp;
using MelonLoader;

[assembly: MelonInfo(typeof(OneHitHarvestMod.OneHitHarvestMod), "OneHitHarvest", "1.0.0", "Scoodlez")]

namespace OneHitHarvestMod
{
    public class OneHitHarvestMod : MelonMod
    {
        internal static MelonPreferences_Category PrefCategory = null!;
        internal static MelonPreferences_Entry<bool> Enabled = null!;

        public override void OnInitializeMelon()
        {
            PrefCategory = MelonPreferences.CreateCategory("OneHitHarvest");
            Enabled = PrefCategory.CreateEntry("Enabled", true,
                description: "When true, all resources (trees, rocks, minerals) break in one hit.");

            LoggerInstance.Msg($"OneHitHarvest loaded. Enabled: {Enabled.Value}");
        }
    }

    [HarmonyPatch(typeof(Damageable), "Damage")]
    public class Patch_Damageable_Damage
    {
        static void Prefix()
        {
            if (OneHitHarvestMod.Enabled.Value)
                Damageable.cheat = DamageableCheat.InfiniteDamage;
        }

        static void Postfix()
        {
            if (OneHitHarvestMod.Enabled.Value)
                Damageable.cheat = DamageableCheat.NormalDamage;
        }
    }
}
