using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(Frozable))]
internal class FrozablePatch
{
    /// <summary>
    /// Replaces all checks for the Ice gem being selected with <see cref="TranspilerHelper.CheckGemCondition"/>.
    /// </summary>
    /// <param name="instructions">The IL instructions of this method. Provided dynamically by Harmony.</param>
    /// <returns>The modified instructions.</returns>
    [HarmonyPatch("Freeze")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceIceGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 112);
    }
}
