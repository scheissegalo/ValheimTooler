using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using ValheimTooler.Core.Extensions;
using ValheimTooler.Utils;

namespace ValheimTooler.Core
{
    public static class FunHacks
    {
        public static bool s_noClip = false;
        public static bool s_moonGravity = false;
        public static bool s_bouncyMode = false;
        public static bool s_superKnockback = false;
        public static bool s_partyHits = false;

        private static Player s_noClipPlayer = null;
        private static bool s_noClipOwnsFly = false;
        private static readonly Dictionary<Collider, bool> s_savedColliders = new Dictionary<Collider, bool>();

        private static bool s_airborne = false;
        private static float s_lastBounce = 0f;

        public static int s_superJumpPercent = 100;
        private static Player s_jumpBasePlayer = null;
        private static float s_baseJumpForce = 0f;
        private static bool s_jumpApplied = false;

        public static int s_sizePercent = 100;
        private static Player s_sizeBasePlayer = null;
        private static Vector3 s_baseScale = Vector3.one;
        private static float s_sizeFactor = 1f;

        public static bool s_carryWeightEnabled = false;
        public static float s_carryWeight = 300f;
        public static string s_carryWeightText = "300";

        public static int s_pickupRadius = 0;
        private static Player s_pickupBasePlayer = null;
        private static float s_basePickupRange = 2f;
        private static bool s_pickupApplied = false;

        public static int s_inventoryRows = 4;
        private static int s_baseInventoryRows = 4;
        private static bool s_inventoryBaseCaptured = false;

        private static readonly Color[] s_confettiColors = new Color[]
        {
            new Color(1f, 0.2f, 0.3f),
            new Color(1f, 0.8f, 0.1f),
            new Color(0.2f, 1f, 0.4f),
            new Color(0.1f, 0.8f, 1f),
            new Color(0.8f, 0.3f, 1f)
        };

        private static Material s_confettiMaterial = null;
        private static float s_nextConfetti = 0f;
        private static readonly System.Random s_confettiRandom = new System.Random();

        public static void Start()
        {
        }

        public static void Update()
        {
            UpdateNoClip();
            UpdateSuperJump();
            UpdateSize();
            UpdatePickupRange();

            if (ConfigManager.s_noClipShortcut.Value.IsDown())
            {
                s_noClip = !s_noClip;
                NotifyToggle("$vt_fun_noclip", s_noClip);
            }
            if (ConfigManager.s_freeCamShortcut.Value.IsDown())
            {
                ToggleFreeCam();
            }
            if (ConfigManager.s_moonGravityShortcut.Value.IsDown())
            {
                s_moonGravity = !s_moonGravity;
                NotifyToggle("$vt_fun_moon_gravity", s_moonGravity);
            }
            if (ConfigManager.s_bouncyModeShortcut.Value.IsDown())
            {
                s_bouncyMode = !s_bouncyMode;
                NotifyToggle("$vt_fun_bouncy", s_bouncyMode);
            }
            if (ConfigManager.s_superKnockbackShortcut.Value.IsDown())
            {
                s_superKnockback = !s_superKnockback;
                NotifyToggle("$vt_fun_super_knockback", s_superKnockback);
            }
            if (ConfigManager.s_partyHitsShortcut.Value.IsDown())
            {
                s_partyHits = !s_partyHits;
                NotifyToggle("$vt_fun_party_hits", s_partyHits);
            }
        }

        public static void DisplayGUI()
        {
            GUILayout.BeginHorizontal();
            {
                GUILayout.BeginVertical();
                {
                    GUILayout.BeginVertical(VTLocalization.instance.Localize("$vt_fun_movement_title"), GUI.skin.box, GUILayout.ExpandWidth(false));
                    {
                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_fun_noclip", s_noClip, ConfigManager.s_noClipShortcut.Value)))
                        {
                            s_noClip = !s_noClip;
                        }
                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_fun_freecam", GameCamera.InFreeFly(), ConfigManager.s_freeCamShortcut.Value)))
                        {
                            ToggleFreeCam();
                        }
                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_fun_moon_gravity", s_moonGravity, ConfigManager.s_moonGravityShortcut.Value)))
                        {
                            s_moonGravity = !s_moonGravity;
                        }
                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_fun_bouncy", s_bouncyMode, ConfigManager.s_bouncyModeShortcut.Value)))
                        {
                            s_bouncyMode = !s_bouncyMode;
                        }
                    }
                    GUILayout.EndVertical();

                    GUILayout.BeginVertical(VTLocalization.instance.Localize("$vt_fun_combat_title"), GUI.skin.box, GUILayout.ExpandWidth(false));
                    {
                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_fun_super_knockback", s_superKnockback, ConfigManager.s_superKnockbackShortcut.Value)))
                        {
                            s_superKnockback = !s_superKnockback;
                        }
                        if (GUILayout.Button(UI.Utils.ToggleButtonLabel("$vt_fun_party_hits", s_partyHits, ConfigManager.s_partyHitsShortcut.Value)))
                        {
                            s_partyHits = !s_partyHits;
                        }

                        GUILayout.Label(VTLocalization.instance.Localize("$vt_fun_super_jump") + " : " + s_superJumpPercent + "%");
                        s_superJumpPercent = Mathf.RoundToInt(GUILayout.HorizontalSlider(s_superJumpPercent, 25f, 500f, GUILayout.ExpandWidth(true)));

                        GUILayout.Label(VTLocalization.instance.Localize("$vt_fun_size") + " : " + s_sizePercent + "%");
                        s_sizePercent = Mathf.RoundToInt(GUILayout.HorizontalSlider(s_sizePercent, 25f, 300f, GUILayout.ExpandWidth(true)));

                        if (GUILayout.Button(VTLocalization.instance.Localize("$vt_fun_reset_sliders")))
                        {
                            s_superJumpPercent = 100;
                            s_sizePercent = 100;
                        }
                    }
                    GUILayout.EndVertical();
                }
                GUILayout.EndVertical();

                GUILayout.BeginVertical();
                {
                    GUILayout.BeginVertical(VTLocalization.instance.Localize("$vt_fun_inventory_title"), GUI.skin.box, GUILayout.ExpandWidth(false));
                    {
                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        GUILayout.BeginHorizontal();
                        {
                            GUILayout.Label(VTLocalization.instance.Localize("$vt_fun_carry_weight") + " :", GUILayout.ExpandWidth(false));
                            s_carryWeightText = GUILayout.TextField(s_carryWeightText, GUILayout.ExpandWidth(true));
                        }
                        GUILayout.EndHorizontal();

                        GUILayout.BeginHorizontal();
                        {
                            if (GUILayout.Button(VTLocalization.instance.Localize("$vt_fun_apply")))
                            {
                                ApplyCarryWeight();
                            }
                            if (GUILayout.Button(VTLocalization.instance.Localize("$vt_fun_reset")))
                            {
                                s_carryWeightEnabled = false;
                            }
                        }
                        GUILayout.EndHorizontal();

                        GUILayout.Label(VTLocalization.instance.Localize("$vt_fun_carry_weight_status") + " : " + (s_carryWeightEnabled ? s_carryWeight.ToString("0") : VTLocalization.instance.Localize("$vt_fun_default")), GUILayout.ExpandWidth(false));

                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        GUILayout.Label(VTLocalization.instance.Localize("$vt_fun_pickup_radius") + " : " + (s_pickupRadius == 0 ? VTLocalization.instance.Localize("$vt_fun_default") : s_pickupRadius.ToString()) , GUILayout.ExpandWidth(false));
                        s_pickupRadius = Mathf.RoundToInt(GUILayout.HorizontalSlider(s_pickupRadius, 0f, 10f, GUILayout.ExpandWidth(true)));

                        GUILayout.Space(EntryPoint.s_boxSpacing);

                        GUILayout.Label(VTLocalization.instance.Localize("$vt_fun_inventory_rows") + " : " + s_inventoryRows, GUILayout.ExpandWidth(false));
                        s_inventoryRows = Mathf.RoundToInt(GUILayout.HorizontalSlider(s_inventoryRows, 1f, 9f, GUILayout.ExpandWidth(true)));

                        GUILayout.BeginHorizontal();
                        {
                            if (GUILayout.Button(VTLocalization.instance.Localize("$vt_fun_apply")))
                            {
                                ApplyInventoryRows();
                            }
                            if (GUILayout.Button(VTLocalization.instance.Localize("$vt_fun_reset")))
                            {
                                ResetInventoryRows();
                            }
                        }
                        GUILayout.EndHorizontal();
                        GUILayout.Label(VTLocalization.instance.Localize("$vt_fun_inventory_hint"), GUILayout.ExpandWidth(false));
                    }
                    GUILayout.EndVertical();
                }
                GUILayout.EndVertical();
            }
            GUILayout.EndHorizontal();
        }

        private static void ToggleFreeCam()
        {
            if (GameCamera.instance != null)
            {
                GameCamera.instance.ToggleFreeFly();
            }
        }

        private static void UpdateNoClip()
        {
            Player player = Player.m_localPlayer;

            if (!s_noClip)
            {
                if (s_noClipPlayer != null || s_savedColliders.Count > 0)
                {
                    DisableNoClip(player);
                }
                return;
            }

            if (player == null)
            {
                s_savedColliders.Clear();
                s_noClipPlayer = null;
                return;
            }

            if (s_noClipPlayer != player)
            {
                DisableNoClip(s_noClipPlayer);
                s_noClipPlayer = player;
            }

            if (!player.IsDebugFlying())
            {
                player.ToggleDebugFly();
                s_noClipOwnsFly = true;
            }

            if (s_savedColliders.Count == 0)
            {
                foreach (Collider collider in player.GetComponentsInChildren<Collider>())
                {
                    s_savedColliders[collider] = collider.enabled;
                    collider.enabled = false;
                }
            }
        }

        private static void DisableNoClip(Player player)
        {
            foreach (KeyValuePair<Collider, bool> saved in s_savedColliders)
            {
                if (saved.Key != null)
                {
                    saved.Key.enabled = saved.Value;
                }
            }
            s_savedColliders.Clear();

            if (s_noClipOwnsFly && player != null && player.IsDebugFlying())
            {
                player.ToggleDebugFly();
            }
            s_noClipOwnsFly = false;
            s_noClipPlayer = null;
        }

        private static void UpdateSuperJump()
        {
            Player player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }

            if (s_jumpBasePlayer != player)
            {
                s_baseJumpForce = player.m_jumpForce;
                s_jumpBasePlayer = player;
            }

            if (s_superJumpPercent == 100)
            {
                if (s_jumpApplied)
                {
                    player.m_jumpForce = s_baseJumpForce;
                    s_jumpApplied = false;
                }
                return;
            }

            s_jumpApplied = true;
            player.m_jumpForce = s_baseJumpForce * (s_superJumpPercent / 100f);
        }

        private static void UpdateSize()
        {
            Player player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }

            if (s_sizeBasePlayer != player)
            {
                s_baseScale = player.transform.localScale;
                s_sizeBasePlayer = player;
            }

            bool canScale = s_sizePercent != 100
                && !player.IsDead()
                && !player.IsAttached()
                && !player.InCutscene()
                && !player.IsTeleporting();

            if (!canScale)
            {
                if (player.transform.localScale != s_baseScale)
                {
                    player.transform.localScale = s_baseScale;
                }
                s_sizeFactor = 1f;
                return;
            }

            s_sizeFactor = s_sizePercent / 100f;
            player.transform.localScale = s_baseScale * s_sizeFactor;
        }

        private static void UpdatePickupRange()
        {
            Player player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }

            if (s_pickupBasePlayer != player)
            {
                s_basePickupRange = player.m_autoPickupRange;
                s_pickupBasePlayer = player;
            }

            if (s_pickupRadius <= 0)
            {
                if (s_pickupApplied)
                {
                    player.m_autoPickupRange = s_basePickupRange;
                    s_pickupApplied = false;
                }
                return;
            }

            s_pickupApplied = true;
            player.m_autoPickupRange = s_pickupRadius;
        }

        private static void ApplyCarryWeight()
        {
            string normalized = s_carryWeightText.Replace(',', '.');
            if (float.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) && value >= 1f && value <= 99999f)
            {
                s_carryWeight = value;
                s_carryWeightEnabled = true;
            }
        }

        private static void ApplyInventoryRows()
        {
            Player player = Player.m_localPlayer;
            if (player == null || InventoryGui.instance == null)
            {
                return;
            }
            if (InventoryGui.IsVisible())
            {
                player.VTSendMessage(VTLocalization.instance.Localize("$vt_fun_inventory_closed"));
                return;
            }

            if (!s_inventoryBaseCaptured)
            {
                s_baseInventoryRows = player.GetInventory().GetHeight();
                s_inventoryBaseCaptured = true;
            }

            player.SetInventorySize(s_inventoryRows);
        }

        private static void ResetInventoryRows()
        {
            Player player = Player.m_localPlayer;
            if (player == null || InventoryGui.instance == null)
            {
                return;
            }
            if (InventoryGui.IsVisible())
            {
                player.VTSendMessage(VTLocalization.instance.Localize("$vt_fun_inventory_closed"));
                return;
            }

            player.SetInventorySize(s_baseInventoryRows);
            s_inventoryRows = s_baseInventoryRows;
        }

        public static void AfterMotion(Character character)
        {
            if (character == null || character != Player.m_localPlayer)
            {
                return;
            }

            if (s_moonGravity)
            {
                Rigidbody body = character.GetComponent<Rigidbody>();
                if (body != null && !body.isKinematic && body.useGravity)
                {
                    body.AddForce(-Physics.gravity * 0.8f, ForceMode.Acceleration);
                }
            }

            if (!s_bouncyMode)
            {
                s_airborne = false;
                return;
            }

            if (!character.IsOnGround())
            {
                s_airborne = true;
                return;
            }

            if (s_airborne
                && Time.time >= s_lastBounce + 0.15f
                && !character.IsDead()
                && !character.IsAttached())
            {
                s_airborne = false;
                s_lastBounce = Time.time;
                character.Jump(false);
            }
        }

        public static void PrepareHit(Character target, ref HitData hit)
        {
            if ((!s_superKnockback && !s_partyHits) || hit == null || target == null)
            {
                return;
            }
            if (target is Player || target.IsDead() || target.GetBaseAI() == null)
            {
                return;
            }

            Player player = Player.m_localPlayer;
            if (player == null || hit.GetAttacker() != player)
            {
                return;
            }
            if (hit.m_damage.GetTotalDamage() <= 0f)
            {
                return;
            }

            if (s_superKnockback && hit.m_pushForce > 0f && !float.IsInfinity(hit.m_pushForce))
            {
                HitData clone = hit.Clone();
                clone.m_pushForce = Mathf.Max(hit.m_pushForce, Mathf.Min(1000f, hit.m_pushForce * 12f));
                hit = clone;
            }

            if (s_partyHits)
            {
                Confetti(hit.m_point);
            }
        }

        public static float ScaleDimension(float value, Character character)
        {
            if (s_sizeFactor == 1f || character == null || character != Player.m_localPlayer)
            {
                return value;
            }
            return value * s_sizeFactor;
        }

        public static float ResolveCarryWeight(Player player, float original)
        {
            if (s_carryWeightEnabled && player == Player.m_localPlayer)
            {
                return s_carryWeight;
            }
            return original;
        }

        private static void Confetti(Vector3 point)
        {
            if (Time.unscaledTime < s_nextConfetti || float.IsNaN(point.sqrMagnitude) || float.IsInfinity(point.sqrMagnitude))
            {
                return;
            }

            if (s_confettiMaterial == null)
            {
                Shader shader = Shader.Find("Sprites/Default");
                if (shader == null)
                {
                    return;
                }
                s_confettiMaterial = new Material(shader)
                {
                    name = "ValheimTooler Party Hits",
                    hideFlags = HideFlags.HideAndDontSave
                };
            }

            s_nextConfetti = Time.unscaledTime + 0.08f;

            GameObject effect = new GameObject("ValheimTooler Party Hit");
            effect.transform.position = point;

            ParticleSystem particles = effect.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = particles.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = 3f;
            main.startSize = 0.065f;
            main.gravityModifier = 0.1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 20;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.enabled = false;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.enabled = false;

            ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
            color.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(Color.white, 1f)
                },
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(1f, 0.55f),
                    new GradientAlphaKey(0f, 1f)
                });
            color.color = gradient;

            ParticleSystemRenderer renderer = effect.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = s_confettiMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            particles.Play();
            for (int i = 0; i < 20; i++)
            {
                ParticleSystem.EmitParams emit = new ParticleSystem.EmitParams();
                emit.position = point;
                emit.velocity = new Vector3(
                    (float)s_confettiRandom.NextDouble() * 3f - 1.5f,
                    1f + (float)s_confettiRandom.NextDouble() * 2f,
                    (float)s_confettiRandom.NextDouble() * 3f - 1.5f);
                emit.startColor = s_confettiColors[i % s_confettiColors.Length];
                emit.startLifetime = 2f + (i % 5) * 0.25f;
                emit.startSize = 0.045f + (i % 3) * 0.015f;
                emit.rotation = i * 47f;
                particles.Emit(emit, 1);
            }

            UnityEngine.Object.Destroy(effect, 3.25f);
        }

        private static void NotifyToggle(string labelCode, bool enabled)
        {
            if (Player.m_localPlayer != null)
            {
                Player.m_localPlayer.VTSendMessage(UI.Utils.ToggleButtonLabel(labelCode, enabled));
            }
        }
    }
}
