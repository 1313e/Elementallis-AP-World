using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ElementallisAP.Enums;
using ElementallisAP.Models;
using ElementallisAP.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal static class SceneEditManager
{
    /// <summary>
    /// Dict holding all scene edits defined by this APMod.
    /// </summary>
    private static readonly Dictionary<ScenesEnum, SceneEditBase> SceneEdits = new();

    /// <summary>
    /// Dict holding all AP locations.
    /// </summary>
    public static readonly Dictionary<ScenesEnum, Dictionary<LocationData, long>> APLocations = new();

    /// <summary>
    /// Gets the ID in <see cref="APLocations"/> used for a location with the given <paramref name="locationType"/> and
    /// <paramref name="index"/> in the Unity <see cref="Scene"/> with the provided <paramref name="sceneName"/>.
    /// </summary>
    /// <param name="sceneName">The name of the Unity <see cref="Scene"/> containing the location.</param>
    /// <param name="locationType">The type of the location.</param>
    /// <param name="index">Optionally the index of this location in this scene.</param>
    /// <returns>The unique ID for this location.</returns>
    public static long GetLocationId(ScenesEnum sceneName, LocationTypesEnum locationType, int index = 0)
    {
        return (int)sceneName*10000+(int)locationType*100+index;
    }

    /// <summary>
    /// Initializes this scene edit manager; loading all configured scene edits into <see cref="SceneEdits"/> and
    /// registering a callback for Unity's <see cref="SceneManager.sceneLoaded"/> event to apply them.
    /// </summary>
    public static void Initialize()
    {
        // Retrieve all SceneEditBase implementations
        var sceneEditTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => typeof(SceneEditBase).IsAssignableFrom(t) && !t.IsAbstract);

        // Initialize all retrieved SceneEditBase implementations and add them to the SceneEdits dict
        foreach (var sceneEditType in sceneEditTypes)
        {
            // Initialize this SceneEdit and store it for later
            var sceneEdit = (SceneEditBase)Activator.CreateInstance(sceneEditType);
            SceneEdits[sceneEdit.SceneName] = sceneEdit;
            
            // Retrieve all AP locations from this SceneEdit and store them as well
            var sceneLocations = new Dictionary<LocationData, long>();
            foreach (var locationData in sceneEdit.APLocations)
            {
                sceneLocations[locationData] = GetLocationId(sceneEdit.SceneName, locationData.LocationType, locationData.Index);
            }
            APLocations[sceneEdit.SceneName] = sceneLocations;
        }
        
        // Register the OnSceneLoaded method to Unity's SceneManager to apply edits after game finishes loading scenes
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    /// <summary>
    /// Callback method for Unity's <see cref="SceneManager.sceneLoaded"/> event.
    /// </summary>
    /// <param name="scene">The Unity <see cref="Scene"/> that was loaded.</param>
    /// <param name="mode">The Unity <see cref="LoadSceneMode"/> of the loaded scene.</param>
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // If the mod is currently disabled, do not apply any scene edits
        if (!Plugin.ApplyMod()) return;

        // If we have an edit for this scene, apply it
        var parsed = Enum.TryParse<ScenesEnum>(scene.name, out var sceneName);
        if (!parsed || !SceneEdits.TryGetValue(sceneName, out var sceneEdit)) return;
        sceneEdit.Apply(scene);
        ReplaceRandomizedLootSprites(scene, sceneName);
    }

    /// <summary>
    /// Replaces the sprites of all freestanding <see cref="Loot"/> objects in the given <paramref name="scene"/> that
    /// are marked as AP locations with the <see cref="Plugin.APSprite"/> sprite.
    /// </summary>
    /// <param name="scene">The Unity <see cref="Scene"/> that was loaded.</param>
    /// <param name="sceneName">The name of the given <paramref name="scene"/>.</param>
    private static void ReplaceRandomizedLootSprites(Scene scene, ScenesEnum sceneName)
    {
        // Retrieve the AP locations in this scene
        var sceneLocations = APLocations[sceneName];
        
        // Loop over all loot objects in this scene
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var loot in root.GetComponentsInChildren<Loot>(true))
            {
                // Check if this loot is an AP location and return immediately if not
                var locationData = new LocationData(LocationTypesEnum.Loot, loot.index);
                if (!loot.active || !sceneLocations.ContainsKey(locationData)) continue;
                
                // If for whatever reason this loot object has no sprite, return as well
                var spriteRenderer = loot.GetComponent<SpriteRenderer>();
                if (!spriteRenderer) continue;
                
                // Override the rendered sprite with the APSprite
                spriteRenderer.sprite = Plugin.APSprite;
                
                // Some sprites have an animator. Replace the sprite in that as well
                var spriteOverride = loot.gameObject.GetComponent<SpriteOverride>() ?? loot.gameObject.AddComponent<SpriteOverride>();
                spriteOverride.targetSprite = spriteRenderer.sprite;
                Plugin.BepinLogger.LogInfo($"[{sceneName}] Replaced sprite for '{loot.transform.parent.name}' with AP sprite.");
            }
        }
    }
}
