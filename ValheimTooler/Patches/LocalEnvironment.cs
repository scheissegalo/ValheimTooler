using HarmonyLib;
using ValheimTooler.Core;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(EnvMan), "FixedUpdate")]
    class LocalEnvironment
    {
        private struct State
        {
            public bool TimeEnabled;
            public float Time;
            public string Weather;
        }

        private static void Prefix(EnvMan __instance, out State __state)
        {
            __state = new State
            {
                TimeEnabled = __instance.m_debugTimeOfDay,
                Time = __instance.m_debugTime,
                Weather = __instance.m_debugEnv
            };

            if (__instance != EnvMan.instance)
            {
                return;
            }

            if (UtilitiesHacks.LocalTimeActive)
            {
                __instance.m_debugTimeOfDay = true;
                __instance.m_debugTime = UtilitiesHacks.CurrentRawTime;
            }

            if (UtilitiesHacks.LocalWeatherActive)
            {
                __instance.m_debugEnv = UtilitiesHacks.CurrentWeather;
            }
        }

        private static void Finalizer(EnvMan __instance, State __state)
        {
            __instance.m_debugTimeOfDay = __state.TimeEnabled;
            __instance.m_debugTime = __state.Time;
            __instance.m_debugEnv = __state.Weather;
        }
    }
}
