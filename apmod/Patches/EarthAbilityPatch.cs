using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(EarthAbility))]
internal class EarthAbilityPatch
{
    /// <summary>
    /// Replaces all checks for the Earth gem being selected with <see cref="TranspilerHelper.CheckGemCondition"/>.
    /// </summary>
    /// <param name="instructions">The IL instructions of this method. Provided dynamically by Harmony.</param>
    /// <returns>The modified instructions.</returns>
    [HarmonyPatch("PlayParticleEffect")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceEarthGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 114);
    }
}
