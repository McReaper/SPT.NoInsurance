using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using NoInsurance.Patches;

namespace NoInsurance
{
    [BepInPlugin("com.mcreaper.noinsurance", "No Insurance", "3.0.0")]
    [BepInDependency("com.sptushonka.core", ">=5.0.0")]
    public class Plugin : BasePlugin
    {
        public static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;

            new SkipInsuranceScreen().Enable();

            LogSource.LogInfo("[No Insurance] plugin loaded!");
        }
    }
}
