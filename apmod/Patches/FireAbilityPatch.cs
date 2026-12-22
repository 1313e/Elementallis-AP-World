using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(FireAbility))]
internal class FireAbilityPatch
{
    [HarmonyPatch("CheckGem")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceFireGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 110);
    }
}
