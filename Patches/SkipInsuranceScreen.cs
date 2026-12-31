using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace NoInsurance.Patches
{
    /// <summary>
    /// MatchmakerOperation.ShowMatchmakerInsuranceScreen builds the insurance screen. Its Next
    /// handler is ShowMatchmakerAcceptScreen. We skip the screen and go straight to accept,
    /// without touching RaidSettings.RaidMode.
    /// </summary>
    internal class SkipInsuranceScreen : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MatchmakerOperation), nameof(MatchmakerOperation.ShowMatchmakerInsuranceScreen));
        }

        [PatchPrefix]
        private static bool Prefix(MatchmakerOperation __instance)
        {
            __instance.ShowMatchmakerAcceptScreen();
            return false;
        }
    }
}
