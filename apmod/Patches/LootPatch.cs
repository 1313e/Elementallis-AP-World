using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ElementallisAP.Enums;
using ElementallisAP.Models;
using ElementallisAP.SceneEdits;
using HarmonyLib;
using UnityEngine.SceneManagement;

namespace ElementallisAP.Patches;

[HarmonyPatch]
internal class LootPatch
{
    /// <summary>
    /// Returns all method definitions of <see cref="Loot.CollectLoot"/>.
    /// </summary>
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods()
    {
        return AccessTools.AllTypes()
            .Where(t => typeof(Loot).IsAssignableFrom(t) && !t.IsAbstract)
            .Select(t => AccessTools.DeclaredMethod(t, "CollectLoot"))
            .Where(m => m != null);
    }

    /// <summary>
    /// Replaces the reward of a freestanding loot object with sending an AP location instead, if this loot is marked as
    /// an AP location.
    /// </summary>
    /// <param name="__instance">The <see cref="Loot"/> instance. Provided dynamically by Harmony.</param>
    /// <returns></returns>
    [HarmonyPrefix]
    private static bool ReplaceLootWithAPLocation(Loot __instance)
    {
        // If the mod is currently disabled or this is not freestanding loot, use vanilla loot process
        if (!Plugin.ApplyMod() || __instance.index < 0) return true;
        
        // Check if this loot is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(SceneManager.GetActiveScene().name, out var sceneName)) return true;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return true;
        if (!sceneLocations.TryGetValue(new LocationData(LocationTypesEnum.Loot, __instance.index), out var apLocationId)) return true;
        
        // Send the location check to the Archipelago server
        Plugin.BepinLogger.LogInfo($"[LootPatch] Picked up randomized loot '{sceneName}:{__instance.index}' -> Sending location ID {apLocationId}");
        Plugin.ArchipelagoClient.SendLocation(apLocationId);
        
        // Mark loot as collected
        __instance.DeactivateLoot();

        // Trigger item sent animation
        Plugin.TriggerImportantItemAnimation(apLocationId, true);
        
        // Make sure to save that this loot was collected and return
        SYSManagers.instance.saveSystem.SaveState();
        return false;
    }
}
