using System;
using System.Collections.Generic;
using System.Linq;
using RapidGUI;
using UnityEngine;
using ValheimTooler.Core.Extensions;
using ValheimTooler.Utils;

namespace ValheimTooler.Core
{
    public static class UtilitiesHacks
    {
        public static bool s_unlimitedEitr = false;
        public static bool s_infiniteJumps = false;
        public static bool s_noStructuralDamage = false;
        public static bool s_disableDurabilityLoss = false;
        public static bool s_disableFoodDegradation = false;
        public static bool s_forgeAlwaysSucceed = false;

        private static int s_timeOfDayMinutes = 720;
        private static bool s_freezeTime = true;
        private static bool s_localTimeActive = false;
        private static float s_localTimeBaseRaw = 0.5f;
        private static float s_localTimeStart = 0f;

        private static string[] s_weatherNames = new string[0];
        private static string s_selectedWeather = "";
        private static bool s_freezeWeather = true;
        private static bool s_localWeatherActive = false;
        private static float s_localWeatherUntil = 0f;

        public static int s_walkSpeedPercent = 100;
        public static int s_swimSpeedPercent = 100;
        public static int s_flySpeedPercent = 100;
        private static Player s_speedBasePlayer = null;
        private static float s_baseSpeed = 0f;
        private static float s_baseWalkSpeed = 0f;
        private static float s_baseRunSpeed = 0f;
        private static float s_baseCrouchSpeed = 0f;
        private static float s_baseSwimSpeed = 0f;
        private static bool s_flyBaseCaptured = false;
        private static int s_baseDebugFlySpeed = 0;
        private static bool s_speedsApplied = false;

        private static float s_durabilityTimer = 0f;

        public static void Start()
        {
            RefreshWeatherNames();
        }

        public static void Update()
        {
            UpdateEnvironmentState();
            UpdateSpeeds();
            UpdateDurability();

            if (ConfigManager.s_unlimitedEitrShortcut.Value.IsDown())
            {
                s_unlimitedEitr = !s_unlimitedEitr;
                NotifyToggle("$vt_util_unlimited_eitr", s_unlimitedEitr);
            }
            if (ConfigManager.s_infiniteJumpsShortcut.Value.IsDown())
            {
                s_infiniteJumps = !s_infiniteJumps;
                NotifyToggle("$vt_util_infinite_jumps", s_infiniteJumps);
            }
            if (ConfigManager.s_noStructuralDamageShortcut.Value.IsDown())
            {
                s_noStructuralDamage = !s_noStructuralDamage;
                NotifyToggle("$vt_util_no_structural_damage", s_noStructuralDamage);
            }
            if (ConfigManager.s_disableDurabilityLossShortcut.Value.IsDown())
            {
                s_disableDurabilityLoss = !s_disableDurabilityLoss;
                NotifyToggle("$vt_util_disable_durability", s_disableDurabilityLoss);
            }
            if (ConfigManager.s_disableFoodDegradationShortcut.Value.IsDown())
            {
                s_disableFoodDegradation = !s_disableFoodDegradation;
                NotifyToggle("$vt_util_disable_food", s_disableFoodDegradation);
            }
            if (ConfigManager.s_forgeAlwaysSucceedShortcut.Value.IsDown())
            {
                s_forgeAlwaysSucceed = !s_forgeAlwaysSucceed;
                NotifyToggle("$vt_util_forge_always_succeed", s_forgeAlwaysSucceed);
            }
        }

        public static void DisplayGUI()
        {
            if (s_weatherNames.Length == 0)
            {
                RefreshWeatherNames();
            }

            GUILayout.BeginHorizontal();
            {
                GUILayout.BeginVertical();
                {
                    GUILayout.BeginVertical(VTLocalization.instance.Localize("$vt_util_combat_title"), GUI.skin.box, GUILayout.ExpandWidth(false));
                    {
                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_util_unlimited_eitr", s_unlimitedEitr, ConfigManager.s_unlimitedEitrShortcut.Value)))
                        {
                            s_unlimitedEitr = !s_unlimitedEitr;
                        }
                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_util_infinite_jumps", s_infiniteJumps, ConfigManager.s_infiniteJumpsShortcut.Value)))
                        {
                            s_infiniteJumps = !s_infiniteJumps;
                        }
                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_util_no_structural_damage", s_noStructuralDamage, ConfigManager.s_noStructuralDamageShortcut.Value)))
                        {
                            s_noStructuralDamage = !s_noStructuralDamage;
                        }
                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_util_disable_durability", s_disableDurabilityLoss, ConfigManager.s_disableDurabilityLossShortcut.Value)))
                        {
                            s_disableDurabilityLoss = !s_disableDurabilityLoss;
                        }
                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_util_disable_food", s_disableFoodDegradation, ConfigManager.s_disableFoodDegradationShortcut.Value)))
                        {
                            s_disableFoodDegradation = !s_disableFoodDegradation;
                        }
                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_util_forge_always_succeed", s_forgeAlwaysSucceed, ConfigManager.s_forgeAlwaysSucceedShortcut.Value)))
                        {
                            s_forgeAlwaysSucceed = !s_forgeAlwaysSucceed;
                        }
                    }
                    GUILayout.EndVertical();

                    GUILayout.BeginVertical(VTLocalization.instance.Localize("$vt_util_quick_actions_title"), GUI.skin.box, GUILayout.ExpandWidth(false));
                    {
                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_quick_heal")))
                        {
                            QuickHeal();
                        }
                        if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_give_rested")))
                        {
                            GiveOneHourRested();
                        }
                        if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_show_seed")))
                        {
                            ShowWorldSeed();
                        }
                        if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_open_log")))
                        {
                            LogHacks.s_showLog = !LogHacks.s_showLog;
                        }
                    }
                    GUILayout.EndVertical();

                    GUILayout.BeginVertical(VTLocalization.instance.Localize("$vt_util_cheats_title"), GUI.skin.box, GUILayout.ExpandWidth(false));
                    {
                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_save_cheats")))
                        {
                            CheatPersistence.Save();
                            NotifyMessage("$vt_util_cheats_saved");
                        }
                        if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_load_cheats")))
                        {
                            CheatPersistence.Load();
                            NotifyMessage("$vt_util_cheats_loaded");
                        }
                    }
                    GUILayout.EndVertical();

                    ShortcutHacks.DisplayGUI();
                }
                GUILayout.EndVertical();

                GUILayout.BeginVertical();
                {
                    GUILayout.BeginVertical(VTLocalization.instance.Localize("$vt_util_speeds_title"), GUI.skin.box, GUILayout.ExpandWidth(false));
                    {
                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        GUILayout.Label(VTLocalization.instance.Localize("$vt_util_speed_walk") + " : " + s_walkSpeedPercent + "%");
                        s_walkSpeedPercent = Mathf.RoundToInt(GUILayout.HorizontalSlider(s_walkSpeedPercent, 10f, 300f, GUILayout.ExpandWidth(true)));

                        GUILayout.Label(VTLocalization.instance.Localize("$vt_util_speed_swim") + " : " + s_swimSpeedPercent + "%");
                        s_swimSpeedPercent = Mathf.RoundToInt(GUILayout.HorizontalSlider(s_swimSpeedPercent, 10f, 300f, GUILayout.ExpandWidth(true)));

                        GUILayout.Label(VTLocalization.instance.Localize("$vt_util_speed_fly") + " : " + s_flySpeedPercent + "%");
                        s_flySpeedPercent = Mathf.RoundToInt(GUILayout.HorizontalSlider(s_flySpeedPercent, 10f, 300f, GUILayout.ExpandWidth(true)));

                        if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_speed_reset")))
                        {
                            s_walkSpeedPercent = 100;
                            s_swimSpeedPercent = 100;
                            s_flySpeedPercent = 100;
                        }
                    }
                    GUILayout.EndVertical();

                    GUILayout.BeginVertical(VTLocalization.instance.Localize("$vt_util_environment_title"), GUI.skin.box, GUILayout.ExpandWidth(false));
                    {
                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        GUILayout.Label(VTLocalization.instance.Localize("$vt_util_time") + " : " + FormatMinute(s_timeOfDayMinutes));
                        s_timeOfDayMinutes = Mathf.RoundToInt(GUILayout.HorizontalSlider(s_timeOfDayMinutes, 0f, 1439f, GUILayout.ExpandWidth(true)));

                        GUILayout.BeginHorizontal();
                        {
                            s_freezeTime = GUILayout.Toggle(s_freezeTime, "");
                            GUILayout.Label(VTLocalization.instance.Localize("$vt_util_time_freeze"));
                        }
                        GUILayout.EndHorizontal();

                        GUILayout.BeginHorizontal();
                        {
                            if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_time_apply")))
                            {
                                ApplyLocalTime();
                            }
                            if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_time_reset")))
                            {
                                ResetLocalTime();
                            }
                        }
                        GUILayout.EndHorizontal();

                        GUILayout.Label(TimeStatus(), GUILayout.ExpandWidth(false));

                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        if (s_weatherNames.Length > 0)
                        {
                            int selectedIndex = Array.IndexOf(s_weatherNames, s_selectedWeather);
                            if (selectedIndex < 0)
                            {
                                selectedIndex = 0;
                                s_selectedWeather = s_weatherNames[0];
                            }

                            GUILayout.BeginHorizontal();
                            {
                                GUILayout.Label(VTLocalization.instance.Localize("$vt_util_weather") + " :", GUILayout.ExpandWidth(false));
                                selectedIndex = RGUI.SelectionPopup(selectedIndex, s_weatherNames);
                                if (selectedIndex >= 0 && selectedIndex < s_weatherNames.Length)
                                {
                                    s_selectedWeather = s_weatherNames[selectedIndex];
                                }
                            }
                            GUILayout.EndHorizontal();
                        }
                        else
                        {
                            GUILayout.Label(VTLocalization.instance.Localize("$vt_util_weather_unavailable"), GUILayout.ExpandWidth(false));
                        }

                        GUILayout.BeginHorizontal();
                        {
                            s_freezeWeather = GUILayout.Toggle(s_freezeWeather, "");
                            GUILayout.Label(VTLocalization.instance.Localize("$vt_util_weather_freeze"));
                        }
                        GUILayout.EndHorizontal();

                        GUILayout.BeginHorizontal();
                        {
                            if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_weather_apply")))
                            {
                                ApplyLocalWeather();
                            }
                            if (GUILayout.Button(VTLocalization.instance.Localize("$vt_util_weather_reset")))
                            {
                                ResetLocalWeather();
                            }
                        }
                        GUILayout.EndHorizontal();

                        GUILayout.Label(WeatherStatus(), GUILayout.ExpandWidth(false));
                        GUILayout.Label(VTLocalization.instance.Localize("$vt_util_local_only_note"), GUILayout.ExpandWidth(false));
                    }
                    GUILayout.EndVertical();
                }
                GUILayout.EndVertical();
            }
            GUILayout.EndHorizontal();
        }

        public static bool LocalTimeActive
        {
            get { return s_localTimeActive; }
        }

        public static float CurrentRawTime
        {
            get
            {
                if (!s_localTimeActive)
                {
                    return 0.5f;
                }
                if (s_freezeTime || EnvMan.instance == null)
                {
                    return s_localTimeBaseRaw;
                }

                float dayLength = Mathf.Max(1f, EnvMan.instance.m_dayLengthSec);
                return Mathf.Repeat(s_localTimeBaseRaw + (Time.unscaledTime - s_localTimeStart) / dayLength, 1f);
            }
        }

        public static bool LocalWeatherActive
        {
            get
            {
                if (!s_localWeatherActive || string.IsNullOrEmpty(s_selectedWeather))
                {
                    return false;
                }
                return s_freezeWeather || Time.unscaledTime < s_localWeatherUntil;
            }
        }

        public static string CurrentWeather
        {
            get { return LocalWeatherActive ? s_selectedWeather : string.Empty; }
        }

        private static void UpdateEnvironmentState()
        {
            if (s_localWeatherActive && !s_freezeWeather && Time.unscaledTime >= s_localWeatherUntil)
            {
                s_localWeatherActive = false;
            }
        }

        private static void UpdateSpeeds()
        {
            Player player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }

            if (!s_flyBaseCaptured)
            {
                s_baseDebugFlySpeed = Character.m_debugFlySpeed;
                s_flyBaseCaptured = true;
            }

            if (s_speedBasePlayer != player)
            {
                s_baseSpeed = player.m_speed;
                s_baseWalkSpeed = player.m_walkSpeed;
                s_baseRunSpeed = player.m_runSpeed;
                s_baseCrouchSpeed = player.m_crouchSpeed;
                s_baseSwimSpeed = player.m_swimSpeed;
                s_speedBasePlayer = player;
            }

            if (s_walkSpeedPercent == 100 && s_swimSpeedPercent == 100 && s_flySpeedPercent == 100)
            {
                if (!s_speedsApplied)
                {
                    return;
                }

                player.m_speed = s_baseSpeed;
                player.m_walkSpeed = s_baseWalkSpeed;
                player.m_runSpeed = s_baseRunSpeed;
                player.m_crouchSpeed = s_baseCrouchSpeed;
                player.m_swimSpeed = s_baseSwimSpeed;
                Character.m_debugFlySpeed = s_baseDebugFlySpeed;
                s_speedsApplied = false;
                return;
            }

            s_speedsApplied = true;

            float walkMultiplier = s_walkSpeedPercent / 100f;
            float swimMultiplier = s_swimSpeedPercent / 100f;
            float flyMultiplier = s_flySpeedPercent / 100f;

            player.m_speed = s_baseSpeed * walkMultiplier;
            player.m_walkSpeed = s_baseWalkSpeed * walkMultiplier;
            player.m_runSpeed = s_baseRunSpeed * walkMultiplier;
            player.m_crouchSpeed = s_baseCrouchSpeed * walkMultiplier;
            player.m_swimSpeed = s_baseSwimSpeed * swimMultiplier;
            Character.m_debugFlySpeed = Mathf.Max(1, Mathf.RoundToInt(s_baseDebugFlySpeed * flyMultiplier));
        }

        private static void UpdateDurability()
        {
            if (!s_disableDurabilityLoss || Time.time < s_durabilityTimer)
            {
                return;
            }
            s_durabilityTimer = Time.time + 0.5f;

            Player player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }

            Inventory inventory = player.GetInventory();
            if (inventory == null)
            {
                return;
            }

            foreach (ItemDrop.ItemData item in inventory.GetAllItems())
            {
                if (item == null || item.m_shared == null || !item.m_shared.m_useDurability)
                {
                    continue;
                }

                float maxDurability = item.GetMaxDurability();
                if (item.m_durability < maxDurability)
                {
                    item.m_durability = maxDurability;
                }
            }
        }

        private static void QuickHeal()
        {
            Player player = Player.m_localPlayer;
            if (player != null)
            {
                player.SetHealth(player.GetMaxHealth());
            }
        }

        private static void GiveOneHourRested()
        {
            Player player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }

            SEMan seman = player.GetSEMan();
            if (seman == null)
            {
                return;
            }

            int previousComfort = player.GetComfortLevel();
            player.SetFieldValue("m_comfortLevel", 60);
            seman.AddStatusEffect(SEMan.s_statusEffectRested, true, 0, 0f, (short)-1);
            player.SetFieldValue("m_comfortLevel", previousComfort);
        }

        private static void ShowWorldSeed()
        {
            Player player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }

            World world = ZNet.instance != null ? ZNet.instance.GetWorld() : null;
            if (world == null || string.IsNullOrEmpty(world.m_seedName))
            {
                player.VTSendMessage(VTLocalization.instance.Localize("$vt_util_seed_unavailable"));
                return;
            }

            player.VTSendMessage(VTLocalization.instance.Localize("$vt_util_seed_message") + " " + world.m_seedName);
        }

        private static void ApplyLocalTime()
        {
            if (EnvMan.instance == null)
            {
                return;
            }

            s_localTimeBaseRaw = ToRaw(s_timeOfDayMinutes / 1440f);
            s_localTimeStart = Time.unscaledTime;
            s_localTimeActive = true;
        }

        private static void ResetLocalTime()
        {
            s_localTimeActive = false;
        }

        private static void ApplyLocalWeather()
        {
            if (EnvMan.instance == null || string.IsNullOrEmpty(s_selectedWeather))
            {
                return;
            }

            s_localWeatherActive = true;
            s_localWeatherUntil = Time.unscaledTime + Mathf.Max(1f, EnvMan.instance.m_environmentDuration);
        }

        private static void ResetLocalWeather()
        {
            s_localWeatherActive = false;
        }

        private static void RefreshWeatherNames()
        {
            if (EnvMan.instance == null)
            {
                return;
            }

            s_weatherNames = EnvMan.instance.m_environments
                .Where(environment => environment != null && !string.IsNullOrEmpty(environment.m_name))
                .Select(environment => environment.m_name)
                .Distinct()
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (s_weatherNames.Length > 0 && (string.IsNullOrEmpty(s_selectedWeather) || !s_weatherNames.Contains(s_selectedWeather)))
            {
                s_selectedWeather = s_weatherNames[0];
            }
        }

        private static string TimeStatus()
        {
            if (!s_localTimeActive)
            {
                return VTLocalization.instance.Localize("$vt_util_time_status_following");
            }
            if (s_freezeTime)
            {
                return VTLocalization.instance.Localize("$vt_util_time_status_frozen");
            }
            return VTLocalization.instance.Localize("$vt_util_time_status_running");
        }

        private static string WeatherStatus()
        {
            if (!LocalWeatherActive)
            {
                return VTLocalization.instance.Localize("$vt_util_weather_status_following");
            }

            string suffix = VTLocalization.instance.Localize(s_freezeWeather ? "$vt_util_weather_status_frozen" : "$vt_util_weather_status_period");
            return VTLocalization.instance.Localize("$vt_util_weather_status_local") + " " + s_selectedWeather + " (" + suffix + ")";
        }

        private static string FormatMinute(int minute)
        {
            return (minute / 60).ToString("00") + ":" + (minute % 60).ToString("00");
        }

        private static float ToRaw(float displayed)
        {
            if (displayed < 0.25f)
            {
                return displayed * 0.6f;
            }
            if (displayed <= 0.75f)
            {
                return 0.15f + (displayed - 0.25f) * 1.4f;
            }
            return 0.85f + (displayed - 0.75f) * 0.6f;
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
