using MelonLoader;

namespace RealisticEatingTime
{
    internal class RealisticEatingTimeMod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            Settings.OnLoad();
        }
    }
}
