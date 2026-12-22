using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(WaterAbility))]
internal class WaterAbilityPatch
{
    [HarmonyPatch("UseAbility")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceWaterGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 113);
    }
}
