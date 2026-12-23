using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(Enemy))]
internal class EnemyPatch
{
    /// <summary>
    /// Replaces all checks for the Wind gem being selected with <see cref="TranspilerHelper.CheckGemCondition"/>.
    /// </summary>
    /// <param name="instructions">The IL instructions of this method. Provided dynamically by Harmony.</param>
    /// <returns>The modified instructions.</returns>
    [HarmonyPatch("OnTriggerEnter2D")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceWindGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 116);
    }
}
