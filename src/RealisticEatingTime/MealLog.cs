using Il2Cpp;
using Il2CppTLD.IntBackedUnit;
using MelonLoader;
using UnityEngine;

namespace RealisticEatingTime
{
    // Read-only bookkeeping for the "ended" log line. Nothing here writes to the game.
    internal static class MealLog
    {
        private class FoodMeal
        {
            internal string name;
            internal bool drink;
            internal bool mustConsumeAll;
            internal float caloriesRemaining;
            internal float startKg;
        }

        private static FoodMeal s_food;
        private static bool s_water;
        private static float s_waterPlannedLiters;

        internal static void ClearFood() => s_food = null;
        internal static void ClearWater() => s_water = false;

        internal static void FoodStarted(GearItem gi)
        {
            s_food = null;
            var food = gi != null ? gi.m_FoodItem : null;
            if (food == null)
                return;
            s_food = new FoodMeal
            {
                name = gi.DisplayName,
                drink = food.m_IsDrink,
                mustConsumeAll = food.m_MustConsumeAll,
                caloriesRemaining = food.m_CaloriesRemaining,
                startKg = gi.GetSingleItemWeightKG(false).ToQuantity(1f),
            };
        }

        // the game already worked out how much it's about to drink
        internal static void WaterStarted(PlayerManager pm)
        {
            s_waterPlannedLiters = pm.m_WaterToDrinkLiters.ToQuantity(1f);
            s_water = true;
        }

        // Prefix of EatingComplete_Internal, before it clears Hunger's over-time counters
        internal static void FoodEnded(bool playerCancel, float progress)
        {
            var meal = s_food;
            s_food = null;
            if (meal == null)
                return;

            float planned, gained;
            if (meal.mustConsumeAll)
            {
                // all or nothing: the game only adds it when the bar filled up
                planned = meal.caloriesRemaining;
                gained = progress >= 0.999f ? planned : 0f;
            }
            else
            {
                var hunger = GameManager.GetHungerComponent();
                if (hunger == null)
                    return;
                planned = hunger.m_CaloriesToAddOverTime;
                gained = planned - hunger.m_CaloriesLeftToAdd;
            }
            gained = Mathf.Clamp(gained, 0f, Mathf.Max(planned, 0f));

            string outcome = playerCancel ? "canceled" : "finished";
            string line = $"{meal.name}: {outcome}, {gained:0} of {planned:0} cal{Percent(gained, planned)}";
            if (meal.drink && meal.caloriesRemaining > 0.01f)
            {
                // drinks weigh about a kilogram per liter
                float share = gained / meal.caloriesRemaining;
                float plannedShare = planned / meal.caloriesRemaining;
                line += $", {meal.startKg * share:0.00} of {meal.startKg * plannedShare:0.00} L";
            }
            MelonLogger.Msg(line);
        }

        // Prefix of OnDrinkWaterComplete. The game removes planned liters * progress from the water
        internal static void WaterEnded(bool playerCancel, float progress)
        {
            if (!s_water)
                return;
            s_water = false;
            float planned = s_waterPlannedLiters;
            float drunk = planned * Mathf.Clamp01(progress);
            string outcome = playerCancel ? "canceled" : "finished";
            MelonLogger.Msg($"Water: {outcome}, {drunk:0.00} of {planned:0.00} L{Percent(drunk, planned)}");
        }

        private static string Percent(float part, float whole) =>
            whole > 0.0001f ? $" ({part / whole * 100f:0}%)" : "";
    }
}
