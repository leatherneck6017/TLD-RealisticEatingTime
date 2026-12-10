using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace RealisticEatingTime
{
    // Vanilla keeps the mouse pointer on screen while a progress bar is up (always, in the Click/Press
    // interaction type). Hide it for eating and drinking bars, nothing else. The bar is canceled with
    // ESC or the gamepad button, never by clicking it, so the pointer isn't needed.
    internal static class MealCursor
    {
        private static bool s_meal;
        private static bool s_barSeen;
        private static float s_startTime;
        private static float s_barGoneTime;
        private static string s_lastState = "";

        internal static void Begin()
        {
            s_meal = true;
            s_barSeen = false;
            s_startTime = Time.realtimeSinceStartup;
            Log("meal started");
        }

        internal static void End()
        {
            if (s_meal)
                Log("meal ended");
            s_meal = false;
        }

        // true while RET's meal is active and the game's progress bar is up
        internal static bool BarRunning()
        {
            if (!s_meal)
                return false;
            float now = Time.realtimeSinceStartup;
            if (InterfaceManager.IsPanelEnabled<Panel_GenericProgressBar>())
            {
                s_barSeen = true;
                s_barGoneTime = now;
                return true;
            }
            // the bar is gone, so the meal is over (the end patches normally clear this first)
            if (s_barSeen && now - s_barGoneTime > 0.5f)
                s_meal = false;
            // it never showed up, so give up after a while
            else if (!s_barSeen && now - s_startTime > 10f)
                s_meal = false;
            return false;
        }

        // why the pointer has to stay, or null when it's safe to hide
        internal static string BlockedBy()
        {
            if (GameManager.m_IsPaused)
                return "game is paused";
            foreach (var panel in InterfaceManager.GetInstance().m_PanelCache.Values)
                if (panel.IsEnabled() && panel.IsOverlayPanel() && panel.TryCast<Panel_GenericProgressBar>() == null)
                    return panel.name + " is open";
            return null;
        }

        // logs only when the state changes, so the log stays short
        internal static void Log(string state)
        {
            if (state == s_lastState)
                return;
            s_lastState = state;
            MelonLogger.Msg("Cursor: " + state);
        }
    }

    // Postfix on the game's own check, so it still runs ShowCursor(false) and locks the pointer
    // exactly as it does when no UI is open.
    [HarmonyPatch(typeof(InterfaceManager), "ShouldEnableMousePointer")]
    internal static class MousePointerPatch
    {
        private static void Postfix(ref bool __result)
        {
            try
            {
                if (!MealCursor.BarRunning())
                {
                    MealCursor.Log("idle");
                    return;
                }
                if (!__result)
                {
                    MealCursor.Log("meal active, already hidden");
                    return;
                }
                string blocked = MealCursor.BlockedBy();
                if (blocked != null)
                {
                    MealCursor.Log("meal active, not hiding: " + blocked);
                    return;
                }
                __result = false;
                MealCursor.Log("meal active, hiding (was show)");
            }
            catch (System.Exception e)
            {
                MealCursor.Log("error: " + e.Message);
            }
        }
    }

    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.OpenAndUseFoodInventoryItem))]
    internal static class CanOpenedPatch
    {
        private static void Postfix() => MealCursor.Begin();
    }
}
