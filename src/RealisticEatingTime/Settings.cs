using System;
using System.IO;
using System.Reflection;
using ModSettings;

namespace RealisticEatingTime
{
    internal class EatingSettings : JsonModSettings
    {
        // keep the json next to the dll in Mods/RealisticEatingTime instead of the Mods root
        public EatingSettings() : base(Path.Combine("RealisticEatingTime", "RealisticEatingTime")) { }

        [Section("Eating")]
        [Name("ENABLE EATING TIME")]
        [Description("Heavier food takes longer to eat. The time follows the weight of what you're about to eat.")]
        public bool EatingEnabled = true;

        [Name("GAME SECONDS PER 0.1 KG")]
        [Description("How many game seconds it takes to eat 0.1 kg of food. 90 means a 1 kg roast takes 15 game minutes.")]
        [Slider(0f, 300f, 61, NumberFormat = "{0,3:D}")]
        public int SecondsPerTenthKg = 90;

        [Section("Drinking")]
        [Name("ENABLE DRINKING TIME")]
        [Description("Drinking takes longer the more you drink. Covers drinking from water bottles and drinks like tea and coffee.")]
        public bool DrinkingEnabled = true;

        [Name("GAME SECONDS PER 0.1 L")]
        [Description("How many game seconds it takes to drink 0.1 liters.")]
        [Slider(0f, 120f, 121, NumberFormat = "{0,3:D}")]
        public int SecondsPerTenthLiter = 12;

        [Section("Limits")]
        [Name("MINIMUM TIME")]
        [Description("No meal or drink takes less than this many real seconds. A bar is never shorter than the vanilla one either.")]
        [Slider(1f, 30f, 30, NumberFormat = "{0,2:D} S")]
        public int MinSeconds = 3;

        [Name("MAXIMUM TIME")]
        [Description("No meal or drink takes longer than this many real seconds, however heavy it is. Vanilla times longer than this are left alone.")]
        [Slider(10f, 600f, 60, NumberFormat = "{0,3:D} S")]
        public int MaxSeconds = 120;
    }

    internal static class Settings
    {
        internal static EatingSettings settings;

        public static void OnLoad()
        {
            string dir = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, "RealisticEatingTime");
            Directory.CreateDirectory(dir);
            try
            {
                settings = new EatingSettings();
            }
            catch (Exception e)
            {
                // an unreadable json would leave us with no settings, so start fresh
                MelonLoader.MelonLogger.Warning("Couldn't read RealisticEatingTime.json, resetting to defaults: " + e.GetBaseException().Message);
                File.Delete(Path.Combine(dir, "RealisticEatingTime.json"));
                settings = new EatingSettings();
            }
            settings.AddToModSettings("REALISTIC EATING TIME");
        }
    }
}
