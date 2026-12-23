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
            var sceneEdit = (SceneEditBase)Activator.CreateInstance(sceneEditType);
            SceneEdits[sceneEdit.SceneName] = sceneEdit;
        }
        
        // Register the OnSceneLoaded method to Unity's SceneManager to apply edits after game finishes loading scenes
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    /// <summary>
    /// Callback method for Unity's <see cref="SceneManager.sceneLoaded"/> event.
    /// </summary>
    /// <param name="scene"></param>
    /// <param name="mode"></param>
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
