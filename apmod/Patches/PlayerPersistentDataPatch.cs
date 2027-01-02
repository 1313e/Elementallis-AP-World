using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(PlayerPersistentData))]
internal class PlayerPersistentDataPatch
{
    /// <summary>
    /// Disables the execution of the <see cref="PlayerPersistentData.RestoreAbilities"/> method, as the game uses it as
    /// a failsafe method to avoid elements not being activated, tying them to the boss containers.
    /// </summary>
    /// <param name="__instance">The <see cref="PlayerPersistentData"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPatch("RestoreAbilities")]
    [HarmonyPrefix]
    private static bool DisableRestoreAbilities(PlayerPersistentData __instance)
    {
        // Disable method if mod is enabled
        return !Plugin.ApplyMod();
    }
}
