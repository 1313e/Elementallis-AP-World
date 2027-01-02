using System;
using ElementallisAP.Enums;
using ElementallisAP.Models;
using ElementallisAP.SceneEdits;
using ElementallisAP.Utils;
using HarmonyLib;
using UnityEngine;

namespace ElementallisAP.Patches;

internal class RedMineralTouchOverride : MonoBehaviour
{
    /// <summary>
    /// The <see cref="RedMineral"/> this override is attached to.
    /// </summary>
    private RedMineral _redMineral;
    /// <summary>
    /// The AP location ID this override should send as a location when triggered.
    /// </summary>
    private long _apLocationId;

    public void Awake()
    {
        _redMineral = GetComponent<RedMineral>();
        _redMineral.col.isTrigger = true;
    }

    /// <summary>
    /// Initializes this override with an AP location ID.
    /// </summary>
    /// <param name="apLocationId">The AP location ID this override should send as a location when triggered.</param>
    public void Initialize(long apLocationId)
    {
        _apLocationId = apLocationId;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // If the node has already been collected, return immediately
        if (!_redMineral || _redMineral.collected) return;

        // If something else than the player is touching the node, return immediately as well
        if (!collision.GetComponent<PlayerController>()) return;
        
        // Send the location check to the Archipelago server
        Plugin.BepinLogger.LogInfo($"[RedMineralPatch] Picked up randomized red mineral '{_redMineral.gameObject.scene.name}:{_redMineral.index}' -> Sending location ID {_apLocationId}");
        Plugin.ArchipelagoClient.SendLocation(_apLocationId);

        // Mark node as collected and hide it (mimics RedMineral.DestroyRedmineral plus Deactivate)
        _redMineral.collected = true;
        var tileBelow = _redMineral.GetComponent<InstantiateTileBelow>();
        if (tileBelow)
        {
            tileBelow.InstantiateTile();
        }
        _redMineral.Deactivate();
        
        // Trigger item sent animation
        Plugin.TriggerImportantItemAnimation(_apLocationId, true);
        
        // Make sure to save that this red mineral was collected
        SYSManagers.instance.saveSystem.SaveState();
    }
}


[HarmonyPatch(typeof(RedMineral))]
internal class RedMineralPatch
{
    /// <summary>
    /// Converts the freestanding Elementadium Ore node into an AP location, if this node is marked as one.
    /// </summary>
    /// <param name="__instance">The <see cref="RedMineral"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPatch("Start")]
    [HarmonyPostfix]
    private static void ConvertRedMineralToAPLocation(RedMineral __instance)
    {
        // If the mod is currently disabled or the node has already been collected, do nothing
        if (!Plugin.ApplyMod() || __instance.collected) return;
        
        // Check if this node is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(__instance.gameObject.scene.name, out var sceneName)) return;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return;
        if (!sceneLocations.TryGetValue(new LocationData(LocationTypesEnum.RedMineral, __instance.index), out var apLocationId)) return;

        // Override the sprite in the node object every frame (in case of animators) with the APSprite
        var spriteRenderer = __instance.spriteRenderer;
        if (spriteRenderer)
        {
            var spriteOverride = spriteRenderer.gameObject.GetComponent<SpriteOverride>() ?? spriteRenderer.gameObject.AddComponent<SpriteOverride>();
            spriteOverride.Initialize(Plugin.APSprite);
            Plugin.BepinLogger.LogInfo($"[{sceneName}] Replaced sprite for '{__instance.name}' with AP sprite.");
        }

        // Disable the health system for the node, if it still has one
        if (__instance.healthSystem)
        {
            __instance.healthSystem.gameObject.SetActive(false);
            Plugin.BepinLogger.LogInfo($"[{sceneName}] Disabled health system for '{__instance.name}'.");
        }

        // Override the collider in the node object with a touch collider
        var touchOverride = __instance.gameObject.GetComponent<RedMineralTouchOverride>() ?? __instance.gameObject.AddComponent<RedMineralTouchOverride>();
        touchOverride.Initialize(apLocationId);
        Plugin.BepinLogger.LogInfo($"[{sceneName}] Replaced collider for '{__instance.name}' with touch collider.");
    }
}
