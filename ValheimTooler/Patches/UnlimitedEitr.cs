using System;
using HarmonyLib;
using ValheimTooler.Core;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(Player), "HaveEitr", new Type[] { typeof(float) })]
    class UnlimitedEitrHave
    {
        private static bool Prefix(Player __instance, ref bool __result)
        {
            if (UtilitiesHacks.s_unlimitedEitr && __instance == Player.m_localPlayer)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(Player), "UseEitr", new Type[] { typeof(float) })]
    class UnlimitedEitrUse
    {
        private static void Prefix(Player __instance, ref float v)
        {
            if (UtilitiesHacks.s_unlimitedEitr && __instance == Player.m_localPlayer)
            {
                v = 0f;
            }
        }
    }
}
