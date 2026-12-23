using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal static class SceneEditManager
{
    /// <summary>
    /// Dict holding all scene edits defined by this APMod.
    /// </summary>
    private static readonly Dictionary<string, SceneEditBase> SceneEdits = new();

    /// <summary>
    /// Dict holding all scene chests that are AP locations.
    /// </summary>
    public static readonly Dictionary<string, long> APChests = new();

    /// <summary>
    /// Gets the key in <see cref="APChests"/> used for a chest with the given `chestIndex` in the Unity
    /// <see cref="Scene"/> with the provided `sceneName`.
    /// </summary>
    /// <param name="sceneName">The name of the Unity <see cref="Scene"/> containing the chest.</param>
    /// <param name="chestIndex">The index of the chest.</param>
    /// <returns>The unique key for this chest.</returns>
    public static string GetChestKey(string sceneName, int chestIndex)
    {
        return $"{sceneName}_{chestIndex}";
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
            
            // Retrieve all chests that are AP locations from this SceneEdit and store them as well
            foreach (var chestIndex in sceneEdit.APChestIndexes)
            {
                APChests[GetChestKey(sceneEdit.SceneName, chestIndex)] = 10000 + APChests.Count();  // TODO: Replace 10000 with the actual offset to use for chests and AP in general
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
        if (SceneEdits.TryGetValue(scene.name, out var sceneEdit))
        {
            sceneEdit.Apply(scene);
        }
    }
}
