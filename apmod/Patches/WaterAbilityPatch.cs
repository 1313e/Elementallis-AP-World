using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(WaterAbility))]
internal class WaterAbilityPatch
{
    /// <summary>
    /// Replaces all checks for the Water gem being selected with <see cref="TranspilerHelper.CheckGemCondition"/>.
    /// </summary>
    /// <param name="instructions">The IL instructions of this method. Provided dynamically by Harmony.</param>
    /// <returns>The modified instructions.</returns>
    [HarmonyPatch("UseAbility")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceWaterGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 113);
    }
}
