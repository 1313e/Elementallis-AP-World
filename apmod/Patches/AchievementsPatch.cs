using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(Achievements))]
internal class AchievementsPatch
{
    /// <summary>
    /// Disables the execution of the <see cref="Achievements.UnlockAchievement"/> method.
    /// </summary>
    /// <param name="__instance">The <see cref="Achievements"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPatch("UnlockAchievement")]
    [HarmonyPrefix]
    private static bool DisableUnlockAchievement(Achievements __instance)
    {
        // Disable method if mod is enabled
        return !Plugin.ApplyMod();
    }
}
