using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ElementallisAP.Enums;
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
    public static readonly Dictionary<string, long> APLocations = new();

    /// <summary>
    /// Gets the key in <see cref="APLocations"/> used for a location with the given `locationData` in the Unity
    /// <see cref="Scene"/> with the provided `sceneName`.
    /// </summary>
    /// <param name="sceneName">The name of the Unity <see cref="Scene"/> containing the location.</param>
    /// <param name="locationType">The type of the location.</param>
    /// <param name="index">Optionally the index of this location in this scene.</param>
    /// <returns>The unique key for this location.</returns>
    public static string GetLocationKey(ScenesEnum sceneName, LocationTypesEnum locationType, int index = 0)
    {
        return $"{sceneName.ToString()}_{locationType.ToString()}_{index}";
    }

    /// <summary>
    /// Gets the ID in <see cref="APLocations"/> used for a location with the given `locationData` in the Unity
    /// <see cref="Scene"/> with the provided `sceneName`.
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
            foreach (var locationData in sceneEdit.APLocations)
            {
                APLocations[GetLocationKey(
                    sceneEdit.SceneName, locationData.LocationType, locationData.Index)
                ] = GetLocationId(sceneEdit.SceneName, locationData.LocationType, locationData.Index);
            }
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
        if (parsed && SceneEdits.TryGetValue(sceneName, out var sceneEdit))
        {
            sceneEdit.Apply(scene);
        }
    }
}
