using HarmonyLib;
using ValheimTooler.Core;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(Player), "GetMaxCarryWeight")]
    class CustomCarryWeight
    {
        private static void Postfix(Player __instance, ref float __result)
        {
            __result = FunHacks.ResolveCarryWeight(__instance, __result);
        }
    }
}
