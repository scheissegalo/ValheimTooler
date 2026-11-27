using System;
using System.Collections.Generic;
using HarmonyLib;
using ValheimTooler.Core;
using ValheimTooler.Utils;

namespace ValheimTooler.Patches
{
    [HarmonyPatch(typeof(Player), "UpdateFood", new Type[] { typeof(float), typeof(bool) })]
    class DisableFoodDegradation
    {
        private struct FoodState
        {
            public Player.Food Food;
            public float Time;
            public float Health;
            public float Stamina;
            public float Eitr;
        }

        private static void Prefix(Player __instance, bool forceUpdate, out List<FoodState> __state)
        {
            __state = null;

            if (!UtilitiesHacks.s_disableFoodDegradation || forceUpdate)
            {
                return;
            }
            if (Player.m_localPlayer == null || __instance != Player.m_localPlayer)
            {
                return;
            }

            List<Player.Food> foods = __instance.GetFieldValue<List<Player.Food>>("m_foods");
            if (foods == null)
            {
                return;
            }

            __state = new List<FoodState>(foods.Count);
            foreach (Player.Food food in foods)
            {
                __state.Add(new FoodState
                {
                    Food = food,
                    Time = food.m_time,
                    Health = food.m_health,
                    Stamina = food.m_stamina,
                    Eitr = food.m_eitr
                });
            }
        }

        private static void Postfix(Player __instance, List<FoodState> __state)
        {
            if (__state == null)
            {
                return;
            }

            List<Player.Food> foods = __instance.GetFieldValue<List<Player.Food>>("m_foods");
            if (foods == null)
            {
                return;
            }

            foreach (FoodState state in __state)
            {
                if (state.Food != null && foods.Contains(state.Food))
                {
                    state.Food.m_time = state.Time;
                    state.Food.m_health = state.Health;
                    state.Food.m_stamina = state.Stamina;
                    state.Food.m_eitr = state.Eitr;
                }
            }
        }
    }
}
