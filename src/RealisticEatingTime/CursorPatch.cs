using HarmonyLib;
using Il2Cpp;
using Il2CppTLD.SaveState;
using MelonLoader;
using UnityEngine;

namespace RealisticEatingTime
{
    // Vanilla keeps the mouse pointer on screen while a progress bar is up, which you only notice
    // once the bar runs for a while. Hide it for eating and drinking bars, nothing else.
    internal static class MealCursor
    {
        private static bool s_meal;
        private static int s_startFrame;

        internal static void Begin()
        {
            s_meal = true;
            s_startFrame = Time.frameCount;
        }

        internal static void End() => s_meal = false;

        internal static bool BarRunning()
        {
            if (!s_meal)
                return false;
            if (InterfaceManager.IsPanelEnabled<Panel_GenericProgressBar>())
                return true;
            // the bar can take a moment to show up after the meal starts
            if (Time.frameCount - s_startFrame > 30)
                s_meal = false;
            return false;
        }

        // true when the pause menu or any other panel is up and may need the pointer
        internal static bool OtherUiOpen()
        {
            if (GameManager.m_IsPaused)
                return true;
            // the accessibility option that turns click-and-hold into a click needs the pointer
            // to cancel the bar, so leave it alone
            var state = SettingsState.Instance;
            if (state != null && state.m_DisableClickHold)
                return true;
            foreach (var panel in InterfaceManager.GetInstance().m_PanelCache.Values)
                if (panel.IsEnabled() && panel.IsOverlayPanel() && panel.TryCast<Panel_GenericProgressBar>() == null)
                    return true;
            return false;
        }
    }

    // Postfix on the game's own check, so the game still runs ShowCursor(false) and locks the
    // pointer exactly as it does when no UI is open.
    [HarmonyPatch(typeof(InterfaceManager), "ShouldEnableMousePointer")]
    internal static class MousePointerPatch
    {
        private static void Postfix(ref bool __result)
        {
            if (!__result || !MealCursor.BarRunning())
                return;
            try
            {
                if (!MealCursor.OtherUiOpen())
                    __result = false;
            }
            catch (System.Exception e)
            {
                MelonLogger.Warning("Couldn't check the mouse pointer: " + e.Message);
            }
        }
    }

    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.OpenAndUseFoodInventoryItem))]
    internal static class CanOpenedPatch
    {
        private static void Postfix() => MealCursor.Begin();
    }
}
