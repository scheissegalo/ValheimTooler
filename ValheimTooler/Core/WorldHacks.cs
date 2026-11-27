using System.Collections.Generic;
using UnityEngine;
using ValheimTooler.Core.Extensions;
using ValheimTooler.Utils;

namespace ValheimTooler.Core
{
    public static class WorldHacks
    {
        public static bool s_wardOverride = false;

        private static bool s_poiVisible = false;
        private static Minimap s_poiMinimap = null;
        private static readonly List<Minimap.PinData> s_poiPins = new List<Minimap.PinData>();

        private static readonly Dictionary<string, string> s_poiNames = new Dictionary<string, string>
        {
            { "Eikthyrnir", "$enemy_eikthyr" },
            { "GDKing", "$enemy_gdking" },
            { "Bonemass", "$enemy_bonemass" },
            { "Dragonqueen", "$enemy_dragon" },
            { "GoblinKing", "$enemy_goblinking" },
            { "Mistlands_DvergrBossEntrance1", "$enemy_seekerqueen" },
            { "FaderLocation", "$enemy_fader" },
            { "DN_Bossroom", "Deep North boss" },
            { "Vendor_BlackForest", "Haldor" },
            { "Hildir_camp", "Hildir" },
            { "BogWitch_Camp", "Bog Witch" }
        };

        private static readonly HashSet<string> s_traders = new HashSet<string>
        {
            "Vendor_BlackForest",
            "Hildir_camp",
            "BogWitch_Camp"
        };

        public static void Start()
        {
        }

        public static void Update()
        {
            if (s_poiVisible && (s_poiMinimap != Minimap.instance || Player.m_localPlayer == null))
            {
                ResetPoi();
            }

            if (ConfigManager.s_wardOverrideShortcut.Value.IsDown())
            {
                s_wardOverride = !s_wardOverride;
                NotifyToggle("$vt_world_ward_override", s_wardOverride);
            }
            if (ConfigManager.s_revealPoiShortcut.Value.IsDown())
            {
                TogglePoi();
            }
        }

        public static void DisplayGUI()
        {
            GUILayout.BeginVertical(VTLocalization.instance.Localize("$vt_world_title"), GUI.skin.box, GUILayout.ExpandWidth(false));
            {
                GUILayout.Space(EntryPoint.s_boxSpacing);

                if (GUILayout.Button(VTLocalization.instance.Localize(s_poiVisible ? "$vt_world_hide_poi" : "$vt_world_reveal_poi")))
                {
                    TogglePoi();
                }

                if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_world_ward_override", s_wardOverride, ConfigManager.s_wardOverrideShortcut.Value)))
                {
                    s_wardOverride = !s_wardOverride;
                }
            }
            GUILayout.EndVertical();
        }

        public static void TogglePoi()
        {
            if (s_poiVisible)
            {
                ResetPoi();
                NotifyMessage("$vt_world_poi_hidden");
                return;
            }

            RevealPoi();
        }

        private static void RevealPoi()
        {
            if (Minimap.instance == null || ZoneSystem.instance == null || Player.m_localPlayer == null)
            {
                NotifyMessage("$vt_world_poi_unavailable");
                return;
            }
            if (!ZoneSystem.instance.LocationsGenerated)
            {
                NotifyMessage("$vt_world_poi_unavailable");
                return;
            }

            s_poiMinimap = Minimap.instance;
            s_poiVisible = true;
            s_poiPins.Clear();

            foreach (ZoneSystem.LocationInstance location in ZoneSystem.instance.GetLocationList())
            {
                ZoneSystem.ZoneLocation zoneLocation = location.m_location;
                if (zoneLocation == null || string.IsNullOrEmpty(zoneLocation.m_prefabName))
                {
                    continue;
                }
                if (!s_poiNames.TryGetValue(zoneLocation.m_prefabName, out string label))
                {
                    continue;
                }
                if (!Finite(location.m_position))
                {
                    continue;
                }

                bool trader = s_traders.Contains(zoneLocation.m_prefabName);
                string name = Localization.instance.Localize(label);
                Minimap.PinData pin = Minimap.instance.AddPin(
                    location.m_position,
                    trader ? Minimap.PinType.Icon3 : Minimap.PinType.Boss,
                    name,
                    false,
                    false);

                if (pin != null)
                {
                    s_poiPins.Add(pin);
                }
            }

            NotifyMessage("$vt_world_poi_revealed");
        }

        private static void ResetPoi()
        {
            if (s_poiMinimap != null)
            {
                foreach (Minimap.PinData pin in s_poiPins)
                {
                    if (pin != null)
                    {
                        s_poiMinimap.RemovePin(pin);
                    }
                }
            }

            s_poiPins.Clear();
            s_poiVisible = false;
            s_poiMinimap = null;
        }

        private static bool Finite(Vector3 value)
        {
            return !float.IsNaN(value.x) && !float.IsNaN(value.y) && !float.IsNaN(value.z)
                && !float.IsInfinity(value.x) && !float.IsInfinity(value.y) && !float.IsInfinity(value.z);
        }

        private static void NotifyToggle(string labelCode, bool enabled)
        {
            if (Player.m_localPlayer != null)
            {
                Player.m_localPlayer.VTSendMessage(UI.Utils.ToggleButtonLabel(labelCode, enabled));
            }
        }

        private static void NotifyMessage(string labelCode)
        {
            if (Player.m_localPlayer != null)
            {
                Player.m_localPlayer.VTSendMessage(VTLocalization.instance.Localize(labelCode));
            }
        }
    }
}
