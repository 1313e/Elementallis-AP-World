using HarmonyLib;
using UnityEngine;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(PlayerHealthSystem))]
internal class PlayerHealthSystemPatch
{
    /// <summary>
    /// Replaces the <see cref="PlayerHealthSystem.AddExtraHearts"/> method with one that properly takes into account
    /// that the player cannot go over 20 hearts.
    /// </summary>
    /// <param name="__instance">The <see cref="PlayerHealthSystem"/> instance. Provided dynamically by Harmony.</param>
    /// <param name="extraHearts">The 'extraHearts' argument of the original method. Provided dynamically by Harmony.</param>
    /// <returns></returns>
    [HarmonyPatch("AddExtraHearts")]
    [HarmonyPrefix]
    private static bool AddExtraHeartsOverflowFix(PlayerHealthSystem __instance, ref int extraHearts)
    {
        // If the mod is currently disabled, use vanilla method immediately
        if (!Plugin.ApplyMod()) return true;
        
        // Make sure that extra hearts cannot make our heart count go over 20
        var maxHearts = __instance.CalculateMaxHealth(SCNManagers.instance.inventorySystem.heartPieces,
            SCNManagers.instance.inventorySystem.heartContainers) / 4;
        extraHearts = Mathf.Min(20 - maxHearts, extraHearts);
        return true;
    }
}
