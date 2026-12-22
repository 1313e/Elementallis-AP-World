using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(Frozable))]
internal class FrozablePatch
{
    [HarmonyPatch("Freeze")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceIceGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 112);
    }
}
