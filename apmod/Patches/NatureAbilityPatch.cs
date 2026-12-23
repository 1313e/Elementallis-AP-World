using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(NatureAbility))]
internal class NatureAbilityPatch
{
    /// <summary>
    /// Replaces all checks for the Nature gem being selected with <see cref="TranspilerHelper.CheckGemCondition"/>.
    /// </summary>
    /// <param name="instructions">The IL instructions of this method. Provided dynamically by Harmony.</param>
    /// <returns>The modified instructions.</returns>
    [HarmonyPatch("UseAbility")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceNatureGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 111);
    }
}
