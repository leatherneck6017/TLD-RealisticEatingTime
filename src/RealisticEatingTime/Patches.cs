using HarmonyLib;
using Il2Cpp;
using Il2CppTLD.IntBackedUnit;
using MelonLoader;
using UnityEngine;

namespace RealisticEatingTime
{
    // The game copies the eat time into the progress bar and into the calories-over-time code when
    // the meal starts. Changing the time just for that call stretches both together, so a meal you
    // cancel halfway still gives you half the calories.
    [HarmonyPatch(typeof(PlayerManager), "UseFoodInventoryItem")]
    internal static class UseFoodPatch
    {
        private static void Prefix(GearItem gi, out float __state)
        {
            __state = -1f;
            MealLog.ClearFood();
            try
            {
                var food = gi != null ? gi.m_FoodItem : null;
                if (food == null)
                    return;
                var s = Settings.settings;
                bool drink = food.m_IsDrink;
                if (drink ? !s.DrinkingEnabled : !s.EatingEnabled)
                    return;

                float kg = Timing.Kg(gi);
                if (kg <= 0f)
                    return;
                float fraction = Timing.EatenFraction(food);
                float amount = kg * fraction;
                // a drink weighs about a kilogram per liter
                float gameSeconds = amount * 10f * (drink ? s.SecondsPerTenthLiter : s.SecondsPerTenthKg);
                float old = food.m_TimeToEatSeconds;
                float now = Timing.Finish(gameSeconds / Timing.GameSecondsPerRealSecond(), old);

                __state = old;
                food.m_TimeToEatSeconds = now;
                MelonLogger.Msg($"{gi.DisplayName}: {amount:0.00} {(drink ? "L" : "kg")}, {old:0.#} s -> {now:0.#} s");
            }
            catch (System.Exception e)
            {
                MelonLogger.Warning("Couldn't work out the eating time: " + e.Message);
            }
        }

        private static void Postfix(GearItem gi, bool __result, float __state)
        {
            if (__state >= 0f && gi != null && gi.m_FoodItem != null)
                gi.m_FoodItem.m_TimeToEatSeconds = __state;
            // only when a meal actually started
            if (__result)
            {
                MealCursor.Begin();
                try { MealLog.FoodStarted(gi); } catch { }
            }
            else
                MealLog.ClearFood();
        }
    }

    // Same idea for drinking water
    [HarmonyPatch(typeof(PlayerManager), "DrinkFromWaterSupply")]
    internal static class DrinkPatch
    {
        private static void Prefix(WaterSupply ws, ItemLiquidVolume volumeAvailable, out float __state)
        {
            __state = -1f;
            MealLog.ClearWater();
            try
            {
                var s = Settings.settings;
                if (ws == null || !s.DrinkingEnabled)
                    return;
                var thirst = GameManager.GetThirstComponent();
                if (thirst == null || thirst.m_ThirstQuenchedPerLiter <= 0f)
                    return;

                // what the game lets you drink: what's there, up to what would quench your thirst.
                // The inventory DRINK action passes -1 L (UseWaterFromGeneralSupply), which means "use the whole supply".
                float inSupply = ws.m_VolumeInLiters.ToQuantity(1f);
                float offered = volumeAvailable.ToQuantity(1f);
                float available = offered < 0f ? inSupply : Mathf.Min(offered, inSupply);
                float liters = Mathf.Min(available, thirst.m_CurrentThirst / thirst.m_ThirstQuenchedPerLiter);
                if (liters <= 0f)
                    return;

                float old = ws.m_TimeToDrinkSeconds;
                float now = Timing.Finish(liters * 10f * s.SecondsPerTenthLiter / Timing.GameSecondsPerRealSecond(), old);

                __state = old;
                ws.m_TimeToDrinkSeconds = now;
                MelonLogger.Msg($"Water: {liters:0.00} L, {old:0.#} s -> {now:0.#} s");
            }
            catch (System.Exception e)
            {
                MelonLogger.Warning("Couldn't work out the drinking time: " + e.Message);
            }
        }

        private static void Postfix(PlayerManager __instance, WaterSupply ws, bool __result, float __state)
        {
            if (__state >= 0f && ws != null)
                ws.m_TimeToDrinkSeconds = __state;
            if (__result)
            {
                MealCursor.Begin();
                try { MealLog.WaterStarted(__instance); } catch { }
            }
            else
                MealLog.ClearWater();
        }
    }

    // End-of-meal log line. Prefixes, so the over-time counters are read before the game clears them.
    [HarmonyPatch(typeof(PlayerManager), "EatingComplete_Internal")]
    internal static class EatingEndPatch
    {
        private static void Prefix(bool playerCancel, float progress)
        {
            MealCursor.End();
            try { MealLog.FoodEnded(playerCancel, progress); } catch { }
        }
    }

    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.OnDrinkWaterComplete))]
    internal static class DrinkEndPatch
    {
        private static void Prefix(bool playerCancel, float progress)
        {
            MealCursor.End();
            try { MealLog.WaterEnded(playerCancel, progress); } catch { }
        }
    }
}
