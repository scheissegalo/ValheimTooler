using System.Collections.Generic;
using RapidGUI;
using UnityEngine;
using ValheimTooler.Configuration;
using ValheimTooler.Utils;

namespace ValheimTooler.Core
{
    public static class ShortcutHacks
    {
        private sealed class ShortcutInfo
        {
            public string LabelKey;
            public ConfigEntry<KeyboardShortcut> Entry;
        }

        private static readonly List<ShortcutInfo> s_shortcuts = new List<ShortcutInfo>();
        private static int s_selected = 0;
        private static ConfigEntry<KeyboardShortcut> s_capturing = null;

        public static void Start()
        {
            s_shortcuts.Clear();

            Add("$vt_sc_toggle_interface", ConfigManager.s_toggleInterfaceKey);
            Add("$vt_player_god_mode", ConfigManager.s_godModeShortCut);
            Add("$vt_player_inf_stamina_me", ConfigManager.s_unlimitedStaminaShortcut);
            Add("$vt_player_fly_mode", ConfigManager.s_flyModeShortcut);
            Add("$vt_player_ghost_mode", ConfigManager.s_ghostModeShortcut);
            Add("$vt_player_no_placement_cost", ConfigManager.s_noPlacementCostShortcut);
            Add("$vt_player_infinite_weight", ConfigManager.s_inventoryInfiniteWeightShortcut);
            Add("$vt_player_instant_craft", ConfigManager.s_instantCraftShortcut);
            Add("$vt_player_power_active_all", ConfigManager.s_guardianPowerAllShortcut);
            Add("$vt_player_heal_all_players", ConfigManager.s_healAllShortcut);
            Add("$vt_entities_drops_button", ConfigManager.s_removeAllDropShortcut);
            Add("$vt_misc_player_esp_button", ConfigManager.s_espPlayersShortcut);
            Add("$vt_misc_monster_esp_button", ConfigManager.s_espMonstersShortcut);
            Add("$vt_misc_dropped_esp_button", ConfigManager.s_espDroppedItemsShortcut);
            Add("$vt_misc_deposit_esp_button", ConfigManager.s_espDepositsShortcut);
            Add("$vt_misc_pickable_esp_button", ConfigManager.s_espPickablesShortcut);
            Add("$vt_misc_dungeon_esp_button", ConfigManager.s_espDungeonsShortcut);
            Add("$vt_util_unlimited_eitr", ConfigManager.s_unlimitedEitrShortcut);
            Add("$vt_util_infinite_jumps", ConfigManager.s_infiniteJumpsShortcut);
            Add("$vt_util_no_structural_damage", ConfigManager.s_noStructuralDamageShortcut);
            Add("$vt_util_disable_durability", ConfigManager.s_disableDurabilityLossShortcut);
            Add("$vt_util_disable_food", ConfigManager.s_disableFoodDegradationShortcut);
            Add("$vt_util_forge_always_succeed", ConfigManager.s_forgeAlwaysSucceedShortcut);
            Add("$vt_fun_noclip", ConfigManager.s_noClipShortcut);
            Add("$vt_fun_freecam", ConfigManager.s_freeCamShortcut);
            Add("$vt_fun_moon_gravity", ConfigManager.s_moonGravityShortcut);
            Add("$vt_fun_bouncy", ConfigManager.s_bouncyModeShortcut);
            Add("$vt_fun_super_knockback", ConfigManager.s_superKnockbackShortcut);
            Add("$vt_fun_party_hits", ConfigManager.s_partyHitsShortcut);
            Add("$vt_world_ward_override", ConfigManager.s_wardOverrideShortcut);
            Add("$vt_world_reveal_poi", ConfigManager.s_revealPoiShortcut);
        }

        private static void Add(string labelKey, ConfigEntry<KeyboardShortcut> entry)
        {
            s_shortcuts.Add(new ShortcutInfo { LabelKey = labelKey, Entry = entry });
        }

        public static void HandleKeyEvent()
        {
            if (s_capturing == null)
            {
                return;
            }

            Event current = Event.current;
            if (current == null || current.type != EventType.KeyDown)
            {
                return;
            }

            if (current.keyCode == KeyCode.Escape)
            {
                s_capturing = null;
                current.Use();
                return;
            }

            if (current.keyCode == KeyCode.None)
            {
                return;
            }

            s_capturing.Value = new KeyboardShortcut(current.keyCode);
            s_capturing = null;
            current.Use();
        }

        public static void DisplayGUI()
        {
            if (s_shortcuts.Count == 0)
            {
                Start();
            }

            GUILayout.BeginVertical(VTLocalization.instance.Localize("$vt_sc_title"), GUI.skin.box, GUILayout.ExpandWidth(false));
            {
                GUILayout.Space(EntryPoint.s_boxSpacing);

                if (s_selected < 0 || s_selected >= s_shortcuts.Count)
                {
                    s_selected = 0;
                }

                string[] labels = new string[s_shortcuts.Count];
                for (int i = 0; i < s_shortcuts.Count; i++)
                {
                    labels[i] = VTLocalization.instance.Localize(s_shortcuts[i].LabelKey);
                }

                s_selected = RGUI.SelectionPopup(s_selected, labels);
                ShortcutInfo selected = s_shortcuts[s_selected];

                GUILayout.BeginHorizontal();
                {
                    if (s_capturing == null)
                    {
                        if (GUILayout.Button(VTLocalization.instance.Localize("$vt_sc_rebind")))
                        {
                            s_capturing = selected.Entry;
                        }
                    }
                    else
                    {
                        GUILayout.Label(VTLocalization.instance.Localize("$vt_sc_press"));
                    }

                    if (GUILayout.Button(VTLocalization.instance.Localize("$vt_sc_clear")))
                    {
                        selected.Entry.Value = new KeyboardShortcut();
                        s_capturing = null;
                    }
                }
                GUILayout.EndHorizontal();

                GUILayout.Label(VTLocalization.instance.Localize("$vt_sc_current") + " : " + selected.Entry.Value.ToString());
            }
            GUILayout.EndVertical();
        }
    }
}
