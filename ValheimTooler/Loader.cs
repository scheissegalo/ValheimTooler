using System;
using System.Reflection;
using HarmonyLib;
using RapidGUI;
using UnityEngine;

namespace ValheimTooler
{
    class Loader
    {
        public static void Init()
        {
            if (Loader.s_entryPoint == null)
            {
                RunPatches();
                Loader.s_entryPoint = new GameObject();
                Loader.s_entryPoint.AddComponent<EntryPoint>();
                Loader.s_entryPoint.AddComponent<RapidGUIBehaviour>();
                UnityEngine.Object.DontDestroyOnLoad(Loader.s_entryPoint);
            }
        }

        private static void RunPatches()
        {
            // Patch each class on its own so a single missing target method in a
            // new game build cannot abort the whole tool.
            foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
            {
                if (type.GetCustomAttributes(typeof(HarmonyPatch), true).Length == 0)
                {
                    continue;
                }

                try
                {
                    s_harmony.CreateClassProcessor(type).Patch();
                }
                catch (Exception ex)
                {
                    ZLog.LogError("[ValheimTooler] Failed to apply patch " + type.FullName + ": " + ex);
                }
            }
        }

        public static void Unload()
        {
            _Unload();
        }
        private static void _Unload()
        {
            GameObject.Destroy(Loader.s_entryPoint);

            s_harmony.UnpatchSelf();
        }

        private static GameObject s_entryPoint = null;
        private static readonly Harmony s_harmony = new Harmony("ValheimTooler");
    }

}
