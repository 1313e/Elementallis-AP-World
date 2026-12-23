using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(FireAbility))]
internal class FireAbilityPatch
{
    /// <summary>
    /// Replaces all checks for the Fire gem being selected with <see cref="TranspilerHelper.CheckGemCondition"/>.
    /// </summary>
    /// <param name="instructions">The IL instructions of this method. Provided dynamically by Harmony.</param>
    /// <returns>The modified instructions.</returns>
    [HarmonyPatch("CheckGem")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceFireGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 110);
    }
}
