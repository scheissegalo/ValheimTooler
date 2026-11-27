using System;
using HarmonyLib;
using ValheimTooler.Core;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(Character), "Damage", new Type[] { typeof(HitData) })]
    class FunHit
    {
        private static void Prefix(Character __instance, ref HitData hit)
        {
            FunHacks.PrepareHit(__instance, ref hit);
        }
    }
}
