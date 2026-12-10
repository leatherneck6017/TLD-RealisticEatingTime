using Il2Cpp;
using Il2CppTLD.IntBackedUnit;
using UnityEngine;

namespace RealisticEatingTime
{
    // the math, kept apart from the patches
    internal static class Timing
    {
        // vanilla day is 120 real minutes, so 12 game seconds go by per real second
        private const float FallbackGameSecondsPerRealSecond = 12f;

        internal static float GameSecondsPerRealSecond()
        {
            try
            {
                float s = GameManager.GetTimeOfDayComponent().GetTODMinutes(1f) * 60f;
                if (s > 0.01f && s < 10000f && !float.IsNaN(s))
                    return s;
            }
            catch { }
            return FallbackGameSecondsPerRealSecond;
        }

        internal static float Kg(GearItem gi)
        {
            // a stack counts as one unit, since only one is eaten at a time
            return gi.GetSingleItemWeightKG(false).ToQuantity(1f);
        }

        // never shorter than vanilla, never shorter than MINIMUM TIME, never longer than MAXIMUM TIME
        // (unless vanilla itself is longer than that)
        internal static float Finish(float wanted, float vanilla)
        {
            var s = Settings.settings;
            float min = Mathf.Max(s.MinSeconds, vanilla);
            float max = Mathf.Max(Mathf.Max(s.MaxSeconds, s.MinSeconds), vanilla);
            return Mathf.Clamp(wanted, min, max);
        }

        // how much of the item vanilla is about to eat, 0 to 1
        // (the room left in the stomach, or the thirst a drink is meant to quench)
        internal static float EatenFraction(FoodItem food)
        {
            if (food.m_MustConsumeAll || food.m_CaloriesRemaining <= 0.01f && !food.m_IsDrink)
                return 1f;

            float thirstFraction = -1f;
            if (food.m_IsDrink && food.m_ReduceThirst > 0f)
            {
                var thirst = GameManager.GetThirstComponent();
                if (thirst != null)
                    thirstFraction = Mathf.Clamp01(thirst.m_CurrentThirst / food.m_ReduceThirst);
            }

            if (food.m_CaloriesRemaining <= 0.01f)
                return thirstFraction >= 0f ? thirstFraction : 1f;

            var hunger = GameManager.GetHungerComponent();
            if (hunger == null)
                return 1f;
            float room = hunger.GetAdjustedMaxReserveCalories() - hunger.GetCalorieReserves();
            float calories = room;
            if (thirstFraction >= 0f)
                calories = Mathf.Max(room, thirstFraction * food.m_CaloriesTotal);
            return Mathf.Clamp01(calories / food.m_CaloriesRemaining);
        }
    }
}
