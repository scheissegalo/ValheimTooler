using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using ValheimTooler.Core;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(InventoryGui), "DoCrafting")]
    class ForgeAlwaysSucceed
    {
        private static float UpgradeChance(float original)
        {
            return UtilitiesHacks.s_forgeAlwaysSucceed ? 1f : original;
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> list = instructions.ToList();
            var chanceField = AccessTools.Field(typeof(ItemDrop.ItemData.SharedData), "m_upgradeChance");
            var replacement = AccessTools.Method(typeof(ForgeAlwaysSucceed), nameof(UpgradeChance));

            if (chanceField == null || replacement == null)
            {
                return list;
            }

            int replacements = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].opcode == OpCodes.Ldfld && Equals(list[i].operand, chanceField))
                {
                    list.Insert(i + 1, new CodeInstruction(OpCodes.Call, replacement));
                    i++;
                    replacements++;
                }
            }

            return replacements > 0 ? list : instructions;
        }
    }
}
