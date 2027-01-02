using System;
using ElementallisAP.Archipelago;
using ElementallisAP.Enums;
using ElementallisAP.Models;
using ElementallisAP.SceneEdits;
using HarmonyLib;
using UnityEngine;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(SEHeartContainer))]
internal class SEHeartContainerPatch
{
    /// <summary>
    /// Replaces the <see cref="SEHeartContainer.OnEnable"/> method with a version that uses the checked locations
    /// instead of events for its decision flow.
    /// </summary>
    /// <param name="__instance">The <see cref="SEHeartContainer"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPatch("OnEnable")]
    [HarmonyPrefix]
    private static bool ReplaceOnEnable(SEHeartContainer __instance)
    {
        // If the mod is currently disabled, do nothing
        if (!Plugin.ApplyMod()) return true;

        // Check if this heart container is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(__instance.gameObject.scene.name, out var sceneName)) return true;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return true;
        if (!sceneLocations.TryGetValue(new LocationData(LocationTypesEnum.HeartContainer), out var heartApLocationId))
            return true;

        // Set the room instance for checking the player's presence in the room during Update
        __instance.room = __instance.GetComponentInParent<Room>();
        
        // Check whether the heart container and the wisp have been collected already
        // Take into account that the wisp may not be marked as an AP location
        var heartContainerCollected = ArchipelagoClient.ServerData.CheckedLocations.Contains(heartApLocationId);
        var wispIsLocation =
            sceneLocations.TryGetValue(new LocationData(LocationTypesEnum.Wisp), out var wispApLocationId);
        var wispCollected = wispIsLocation
            ? ArchipelagoClient.ServerData.CheckedLocations.Contains(wispApLocationId)
            : SCNManagers.instance.eventLog.HasEventHappened("Restored" + __instance.element);

        // Handle the situation where the heart container has not been collected yet
        if (__instance.bossSpawner.isDefeated && !heartContainerCollected)
        {
            // Enable the collider plus the spawning animation
            __instance.heartContainerObject.GetComponent<Collider2D>().enabled = true;
            foreach (Transform child in __instance.heartContainerObject.transform)
            {
                child.gameObject.SetActive(true);
            }
            return false;
        }

        // Handle the situation where the heart container has been collected, but the wisp has not
        if (__instance.bossSpawner.isDefeated && __instance.heartContainerObject && heartContainerCollected && !wispCollected)
        {
            // Make the tiles to the boss container room appear slowly
            var heartContainer = __instance.heartContainerObject.GetComponent<HeartContainer>();
            heartContainer.MakeTilesDissapear(false);
            UnityEngine.Object.Destroy(heartContainer.gameObject);

            // Replay the wisp moving animation
            __instance.MoveWispToInitial();
            return false;
        }

        // Handle the situation where the wisp has been collected (and thus also the heart container)
        if (wispCollected && __instance.heartContainerObject)
        {
            // Make the tiles to the boss container room appear instantly
            var heartContainer = __instance.heartContainerObject.GetComponent<HeartContainer>();
            heartContainer.MakeTilesDissapear(true);
            UnityEngine.Object.Destroy(heartContainer.gameObject);
        }

        // Do not execute the original method
        return false;
    }

    /// <summary>
    /// Replaces the <see cref="SEHeartContainer.Update"/> method with a version that uses the checked locations instead
    /// of events for its decision flow.
    /// </summary>
    /// <param name="__instance">The <see cref="SEHeartContainer"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPatch("Update")]
    [HarmonyPrefix]
    private static bool ReplaceUpdate(SEHeartContainer __instance)
    {
        // If the mod is currently disabled, do nothing
        if (!Plugin.ApplyMod()) return true;

        // Check if this heart container is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(__instance.gameObject.scene.name, out var sceneName)) return true;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return true;
        if (!sceneLocations.TryGetValue(new LocationData(LocationTypesEnum.Wisp), out var wispApLocationId))  return true;
        
        // Make sure the player is standing still looking up in the middle of the room during the wisp moving cutscene
        if (__instance.movingPlayer &&
            Vector2.Distance(SCNManagers.instance.player.transform.position, __instance.playerDestination.position) < 0.01)
        {
            SCNManagers.instance.player.SetFacingDirection(Vector2.up);
            __instance.movingPlayer = false;
        }

        // If the wisp has not been collected yet, play the wisp moving cutscene
        var wispChecked = ArchipelagoClient.ServerData.CheckedLocations.Contains(wispApLocationId);
        if (__instance.hasFinished || !__instance.room.playerIsInThisRoom || !__instance.bossSpawner.isDefeated ||
            wispChecked) return false;
        __instance.hasFinished = true;
        __instance.GetComponent<PlayMakerFSM>().SendEvent("StartCutscene");

        // Do not execute the original method
        return false;
    }
}
