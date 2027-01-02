using System;
using ElementallisAP.Enums;
using ElementallisAP.Models;
using ElementallisAP.SceneEdits;
using ElementallisAP.Utils;
using HarmonyLib;
using UnityEngine;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(HeartContainer))]
internal class HeartContainerPatch
{
    /// <summary>
    /// Replaces the sprite of the heart container with the AP sprite instead.
    /// </summary>
    /// <param name="__instance">The <see cref="HeartContainer"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPatch("Start")]
    [HarmonyPostfix]
    private static void ReplaceSpriteWithAPSprite(HeartContainer __instance)
    {
        // If the mod is currently disabled, do nothing
        if (!Plugin.ApplyMod()) return;
        
        // Check if this heart container is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(__instance.gameObject.scene.name, out var sceneName)) return;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return;
        if (!sceneLocations.ContainsKey(new LocationData(LocationTypesEnum.HeartContainer))) return;
        
        // Swap sprite on root or child SpriteRenderer (some use root; some use child) with SpriteOverride
        var spriteRenderer = __instance.GetComponentInChildren<SpriteRenderer>(true);
        if (!spriteRenderer) return;
        var spriteOverride = spriteRenderer.gameObject.GetComponent<SpriteOverride>()
                             ?? spriteRenderer.gameObject.AddComponent<SpriteOverride>();
        spriteOverride.Initialize(Plugin.APSprite);
        Plugin.BepinLogger.LogInfo($"[{sceneName}] Replaced sprite for '{__instance.name}' with AP sprite.");
    }
    
    /// <summary>
    /// Replaces the collision trigger with sending an AP location instead.
    /// </summary>
    /// <param name="__instance">The <see cref="HeartContainer"/> instance. Provided dynamically by Harmony.</param>
    /// <param name="collision">The 'collision' argument of the original method. Provided dynamically by Harmony.</param>
    [HarmonyPatch("OnTriggerEnter2D")]
    [HarmonyPrefix]
    private static bool ReplaceTriggerWithAPLocation(HeartContainer __instance, Collider2D collision)
    {
        // If the mod is currently disabled, use vanilla pickup behavior
        if (!Plugin.ApplyMod()) return true;
        
        // Check if this heart container is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(__instance.gameObject.scene.name, out var sceneName)) return true;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return true;
        if (!sceneLocations.TryGetValue(new LocationData(LocationTypesEnum.HeartContainer), out var apLocationId)) return true;

        // If something else than the player is touching the trigger, do nothing
        if (!collision.GetComponent<PlayerController>() || __instance.collided) return false;
        
        // Send the location check to the Archipelago server
        Plugin.BepinLogger.LogInfo($"[HeartContainerPatch] Picked up randomized heart container '{sceneName}:{0}' -> Sending location ID {apLocationId}");
        Plugin.ArchipelagoClient.SendLocation(apLocationId);

        // Mark heart container as collided with (I don't think this is actually needed, but the original sets it)
        __instance.collided = true;

        // If this heart container has a scripted event condition configured, trigger it. Destroy the object afterward
        if (!__instance.condition && __instance.scriptedEvent)
        {
            __instance.condition = __instance.scriptedEvent.GetComponent<Condition>();
        }
        if (__instance.condition)
        {
            __instance.condition.Activate();
        }
        UnityEngine.Object.Destroy(__instance.gameObject);
        
        // Define additional OnDialogEnded callback method that triggers the 'MakeTilesDissapear' method, if configured
        void OnAPHeartDialogEnded(DialogBox box)
        {
            box.onDialogEnded -= OnAPHeartDialogEnded;
            if (__instance.tilesDissapear)
            {
                __instance.MakeTilesDissapear();
            }
        }
        
        // Register the additional callback method
        var dialogBox = SCNManagers.instance.menu.GetComponentInChildren<StaticDialogBox>();
        dialogBox.onDialogEnded -= OnAPHeartDialogEnded;
        dialogBox.onDialogEnded += OnAPHeartDialogEnded;
        
        // Trigger item sent animation
        Plugin.TriggerImportantItemAnimation(apLocationId, true);
        
        // Make sure to save that this item was collected
        SYSManagers.instance.saveSystem.SaveState();
        return false;
    }
}
