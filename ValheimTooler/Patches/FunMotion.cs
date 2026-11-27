using System;
using HarmonyLib;
using ValheimTooler.Core;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(Character), "UpdateMotion", new Type[] { typeof(float) })]
    class FunMotion
    {
        private static void Postfix(Character __instance)
        {
            FunHacks.AfterMotion(__instance);
        }
    }
}
