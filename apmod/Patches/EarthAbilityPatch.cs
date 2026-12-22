using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(EarthAbility))]
internal class EarthAbilityPatch
{
    [HarmonyPatch("PlayParticleEffect")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceEarthGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 114);
    }
}
