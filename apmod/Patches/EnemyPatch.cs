using System.Collections.Generic;
using ElementallisAP.Utils;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(Enemy))]
internal class EnemyPatch
{
    [HarmonyPatch("OnTriggerEnter2D")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ReplaceWindGemChecks(IEnumerable<CodeInstruction> instructions)
    {
        return TranspilerHelper.ReplaceGemChecks(instructions, 116);
    }
}
