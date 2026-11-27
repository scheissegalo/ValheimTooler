using HarmonyLib;
using ValheimTooler.Core;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(PrivateArea), "HaveLocalAccess")]
    class WardOverride
    {
        private static bool Prefix(ref bool __result)
        {
            if (WorldHacks.s_wardOverride)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }
}
