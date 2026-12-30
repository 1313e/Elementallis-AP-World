using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;

namespace ElementallisAP.Utils;

internal static class TranspilerHelper
{
    /// <summary>
    /// Checks whether the gem item with given <paramref name="gemId"/> should apply for its corresponding ability.
    /// </summary>
    /// <remarks>
    /// If the APMod is applied, this replaces the vanilla check "gem is equipped" with "owns gem".
    /// </remarks>
    /// <param name="gemId">The ID of the gem item to check.</param>
    public static bool CheckGemCondition(int gemId)
    {
        // If the mod is currently enabled, we solely check if the player has the gem, not whether it is equipped
        if (Plugin.ApplyMod())
        {
            return SCNManagers.instance.inventorySystem.HasItem(gemId);
        }
        
        // Else, use the vanilla check of checking if gem is equipped
        return SCNManagers.instance.inventorySystem.gemEquiped
               && SCNManagers.instance.inventorySystem.gemEquiped.id == gemId;
    }
    
    /// <summary>
    /// Replaces the gem item check for gem with given <paramref name="gemId"/> in the provided <paramref name="instructions"/> to use.
    /// <see cref="CheckGemCondition"/> instead.
    /// </summary>
    /// <param name="instructions">The IL instructions of the method to patch.</param>
    /// <param name="gemId">The ID of the gem item to check for.</param>
    /// <returns>The modified instructions</returns>
    public static IEnumerable<CodeInstruction> ReplaceGemChecks(IEnumerable<CodeInstruction> instructions, int gemId)
    {
        // Create a pattern for the condition "SCNManagers.instance.inventorySystem.gemEquiped && SCNManagers.instance.inventorySystem.gemEquiped.id == gemId"
        var pattern = new CodeMatch[]
        {
            new(OpCodes.Ldsfld, AccessTools.Field(typeof(SCNManagers), nameof(SCNManagers.instance))),
            new(OpCodes.Ldfld,
                AccessTools.Field(typeof(SCNManagers), nameof(SCNManagers.instance.inventorySystem))),
            new(OpCodes.Ldfld,
                AccessTools.Field(typeof(InventorySystem), nameof(InventorySystem.gemEquiped))),
            new(OpCodes.Call,
                AccessTools.Method(typeof(UnityEngine.Object), "op_Implicit", [typeof(UnityEngine.Object)])),
            new(i => i.opcode == OpCodes.Brfalse || i.opcode == OpCodes.Brfalse_S),
            new(OpCodes.Ldsfld, AccessTools.Field(typeof(SCNManagers), nameof(SCNManagers.instance))),
            new(OpCodes.Ldfld,
                AccessTools.Field(typeof(SCNManagers), nameof(SCNManagers.instance.inventorySystem))),
            new(OpCodes.Ldfld,
                AccessTools.Field(typeof(InventorySystem), nameof(InventorySystem.gemEquiped))),
            new(OpCodes.Ldfld, AccessTools.Field(typeof(Item), nameof(Item.id))),
            new(i => i.LoadsConstant(gemId)),
            new(i => i.opcode == OpCodes.Bne_Un || i.opcode == OpCodes.Bne_Un_S)
        };
        
        // Loop over all instructions and replace each instance of the pattern with CheckGemCondition
        var matcher = new CodeMatcher(instructions);
        while (true)
        {
            // Find the next instance of the pattern
            matcher.MatchForward(false, pattern);
            
            // If the pattern cannot be found anymore, just exit
            if (matcher.IsInvalid)
            {
                break;
            }
            
            // Replace the pattern matched above with "TranspilerHelper.CheckGemCondition(gemId)"
            var jumpLabel = matcher.InstructionAt(pattern.Length - 1).operand;
            matcher.RemoveInstructions(pattern.Length)
                .InsertAndAdvance(
                    new CodeInstruction(OpCodes.Ldc_I4, gemId),
                    new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(TranspilerHelper), nameof(CheckGemCondition))),
                    new CodeInstruction(OpCodes.Brfalse, jumpLabel)
                );
        }
        
        // Return the newly constructed instructions
        return matcher.InstructionEnumeration();
    }
}
