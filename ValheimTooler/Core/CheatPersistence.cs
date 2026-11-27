using UnityEngine;
using ValheimTooler.Utils;

namespace ValheimTooler.Core
{
    public static class CheatPersistence
    {
        public static void Load()
        {
            UtilitiesHacks.s_unlimitedEitr = ConfigManager.s_savedUnlimitedEitr.Value;
            UtilitiesHacks.s_infiniteJumps = ConfigManager.s_savedInfiniteJumps.Value;
            UtilitiesHacks.s_noStructuralDamage = ConfigManager.s_savedNoStructuralDamage.Value;
            UtilitiesHacks.s_disableDurabilityLoss = ConfigManager.s_savedDisableDurabilityLoss.Value;
            UtilitiesHacks.s_disableFoodDegradation = ConfigManager.s_savedDisableFoodDegradation.Value;
            UtilitiesHacks.s_forgeAlwaysSucceed = ConfigManager.s_savedForgeAlwaysSucceed.Value;
            UtilitiesHacks.s_walkSpeedPercent = Mathf.Clamp(ConfigManager.s_savedWalkSpeedPercent.Value, 10, 300);
            UtilitiesHacks.s_swimSpeedPercent = Mathf.Clamp(ConfigManager.s_savedSwimSpeedPercent.Value, 10, 300);
            UtilitiesHacks.s_flySpeedPercent = Mathf.Clamp(ConfigManager.s_savedFlySpeedPercent.Value, 10, 300);

            FunHacks.s_noClip = ConfigManager.s_savedNoClip.Value;
            FunHacks.s_moonGravity = ConfigManager.s_savedMoonGravity.Value;
            FunHacks.s_bouncyMode = ConfigManager.s_savedBouncyMode.Value;
            FunHacks.s_superKnockback = ConfigManager.s_savedSuperKnockback.Value;
            FunHacks.s_partyHits = ConfigManager.s_savedPartyHits.Value;
            FunHacks.s_superJumpPercent = Mathf.Clamp(ConfigManager.s_savedSuperJumpPercent.Value, 25, 500);
            FunHacks.s_sizePercent = Mathf.Clamp(ConfigManager.s_savedSizePercent.Value, 25, 300);
            FunHacks.s_pickupRadius = Mathf.Clamp(ConfigManager.s_savedPickupRadius.Value, 0, 10);
            FunHacks.s_inventoryRows = Mathf.Clamp(ConfigManager.s_savedInventoryRows.Value, 1, 9);
            FunHacks.s_carryWeightEnabled = ConfigManager.s_savedCarryWeightEnabled.Value;
            FunHacks.s_carryWeight = Mathf.Clamp(ConfigManager.s_savedCarryWeight.Value, 1f, 99999f);
            FunHacks.s_carryWeightText = FunHacks.s_carryWeight.ToString("0.##");
            EntitiesItemsHacks.s_spawnTamed = ConfigManager.s_savedSpawnTamed.Value;
            WorldHacks.s_wardOverride = ConfigManager.s_savedWardOverride.Value;
        }

        public static void Save()
        {
            ConfigManager.s_savedUnlimitedEitr.Value = UtilitiesHacks.s_unlimitedEitr;
            ConfigManager.s_savedInfiniteJumps.Value = UtilitiesHacks.s_infiniteJumps;
            ConfigManager.s_savedNoStructuralDamage.Value = UtilitiesHacks.s_noStructuralDamage;
            ConfigManager.s_savedDisableDurabilityLoss.Value = UtilitiesHacks.s_disableDurabilityLoss;
            ConfigManager.s_savedDisableFoodDegradation.Value = UtilitiesHacks.s_disableFoodDegradation;
            ConfigManager.s_savedForgeAlwaysSucceed.Value = UtilitiesHacks.s_forgeAlwaysSucceed;
            ConfigManager.s_savedWalkSpeedPercent.Value = UtilitiesHacks.s_walkSpeedPercent;
            ConfigManager.s_savedSwimSpeedPercent.Value = UtilitiesHacks.s_swimSpeedPercent;
            ConfigManager.s_savedFlySpeedPercent.Value = UtilitiesHacks.s_flySpeedPercent;

            ConfigManager.s_savedNoClip.Value = FunHacks.s_noClip;
            ConfigManager.s_savedMoonGravity.Value = FunHacks.s_moonGravity;
            ConfigManager.s_savedBouncyMode.Value = FunHacks.s_bouncyMode;
            ConfigManager.s_savedSuperKnockback.Value = FunHacks.s_superKnockback;
            ConfigManager.s_savedPartyHits.Value = FunHacks.s_partyHits;
            ConfigManager.s_savedSuperJumpPercent.Value = FunHacks.s_superJumpPercent;
            ConfigManager.s_savedSizePercent.Value = FunHacks.s_sizePercent;
            ConfigManager.s_savedPickupRadius.Value = FunHacks.s_pickupRadius;
            ConfigManager.s_savedInventoryRows.Value = FunHacks.s_inventoryRows;
            ConfigManager.s_savedCarryWeightEnabled.Value = FunHacks.s_carryWeightEnabled;
            ConfigManager.s_savedCarryWeight.Value = FunHacks.s_carryWeight;
            ConfigManager.s_savedSpawnTamed.Value = EntitiesItemsHacks.s_spawnTamed;
            ConfigManager.s_savedWardOverride.Value = WorldHacks.s_wardOverride;
        }
    }
}
