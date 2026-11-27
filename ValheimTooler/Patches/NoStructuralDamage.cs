using System;
using HarmonyLib;
using ValheimTooler.Core;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(WearNTear), "ApplyDamage", new Type[] { typeof(float), typeof(HitData) })]
    class NoStructuralDamage
    {
        private static void Prefix(ref float damage)
        {
            if (UtilitiesHacks.s_noStructuralDamage)
            {
                damage = 0f;
            }
        }
    }
}
