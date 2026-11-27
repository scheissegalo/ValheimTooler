using System;
using HarmonyLib;
using ValheimTooler.Core;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(Character), "GetHeight", new Type[] { })]
    class SizeHeight
    {
        private static void Postfix(Character __instance, ref float __result)
        {
            __result = FunHacks.ScaleDimension(__result, __instance);
        }
    }

    [HarmonyPatch(typeof(Character), "GetRadius", new Type[] { })]
    class SizeRadius
    {
        private static void Postfix(Character __instance, ref float __result)
        {
            __result = FunHacks.ScaleDimension(__result, __instance);
        }
    }
}
