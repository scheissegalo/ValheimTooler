using System;
using HarmonyLib;
using ValheimTooler.Core;
using ValheimTooler.Utils;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(Character), "Jump", new Type[] { typeof(bool) })]
    class InfiniteJumps
    {
        private static void Prefix(Character __instance, bool force)
        {
            if (force || !UtilitiesHacks.s_infiniteJumps)
            {
                return;
            }
            if (Player.m_localPlayer == null || __instance != Player.m_localPlayer)
            {
                return;
            }
            if (__instance.IsOnGround() || GrapplingPoint.m_localGrappler != null)
            {
                return;
            }
            if (!ZInput.GetButtonDown("Jump") && !ZInput.GetButtonDown("JoyJump"))
            {
                return;
            }

            // IsOnGround() checks this private timer. Refreshing it for this
            // single Jump() call lets the original jump logic run in mid-air.
            __instance.SetFieldValue("m_lastGroundTouch", 0f);
        }
    }
}
