using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(NatureAbility))]
internal class NatureAbilityPatch
{
    [HarmonyPatch("UseAbility")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceNatureGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 111);
    }
}
