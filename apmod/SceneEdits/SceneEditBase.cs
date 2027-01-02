using ElementallisAP.Enums;
using ElementallisAP.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal abstract class SceneEditBase
{
    /// <summary>
    /// The name of the scene in Unity's <see cref="SceneManager"/> this edit applies to.
    /// </summary>
    public abstract ScenesEnum SceneName { get;  }
    
    /// <summary>
    /// List of AP locations in this scene.
    /// </summary>
    public abstract LocationData[] APLocations { get;  }
    
    /// <summary>
    /// List of AP location replacements in this scene.
    /// </summary>
    public abstract LocationReplacementData[] APLocationReplacements { get; }
    
    /// <summary>
    /// Applies the edits required for this scene.
    /// </summary>
    /// <param name="scene">The Unity <see cref="Scene"/> belonging to the given <see cref="SceneName"/>.</param>
    public abstract void Apply(Scene scene);
    
    /// <summary>
    /// Finds an object with the given <paramref name="name"/> in the provided <paramref name="scene"/> and returns it if found.
    /// </summary>
    /// <param name="scene">The Unity <see cref="Scene"/> to search.</param>
    /// <param name="name">The name of the object to find in the <paramref name="scene"/>.</param>
    /// <param name="targetPosition">Optionally the position this object is located at. Should only be used if there are
    /// multiple objects with the same name in the given <paramref name="scene"/>.</param>
    /// <param name="tolerance">The spatial tolerance when searching for an object by position.</param>
    /// <returns>The found object or null if no object could be found.</returns>
    public GameObject FindObject(Scene scene, string name, Vector2? targetPosition = null, float tolerance = 0.1f)
    {
        // Loop over all objects in this scene
        foreach (var root in scene.GetRootGameObjects())
        {
            // Search through all components in this object (parent plus children) to find our object
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name != name) continue;
                if (!targetPosition.HasValue || Vector2.Distance(t.position, targetPosition.Value) < tolerance)
                {
                    return t.gameObject;
                }
            }
        }

        // If we are still here, then the object was not found. Log this for debugging purposes.
        var locationText = targetPosition.HasValue ? $" at {targetPosition.Value}" : "";
        Plugin.BepinLogger.LogWarning($"[{SceneName}] Could not find '{name}'{locationText}!");
        return null;
    }
    
    /// <summary>
    /// Disables the object with the given <paramref name="name"/> in the provided <paramref name="scene"/>.
    /// </summary>
    /// <param name="scene">The Unity <see cref="Scene"/> to search.</param>
    /// <param name="name">The name of the object to disable in the <paramref name="scene"/>.</param>
    /// <param name="targetPosition">Optionally the position this object is located at. Should only be used if there are
    /// multiple objects with the same name in the given <paramref name="scene"/>.</param>
    /// <param name="tolerance">The spatial tolerance when searching for an object by position.</param>
    /// <returns>Whether the object was successfully located and disabled.</returns>
    protected bool DisableObject(Scene scene, string name, Vector2? targetPosition = null, float tolerance = 0.1f)
    {
        // Find the object and return immediately if it cannot be found
        var target = FindObject(scene, name, targetPosition, tolerance);
        if (target == null) return false;

        // Disable the object and return
        target.SetActive(false);
        var locationText = targetPosition.HasValue ? $" at {targetPosition.Value}" : "";
        Plugin.BepinLogger.LogInfo($"[{SceneName}] Disabled '{name}'{locationText}.");
        return true;
    }
    
    /// <summary>
    /// Destroys the object with the given <paramref name="name"/> in the provided <paramref name="scene"/>.
    /// </summary>
    /// <param name="scene">The Unity <see cref="Scene"/> to search.</param>
    /// <param name="name">The name of the object to destroy in the <paramref name="scene"/>.</param>
    /// <param name="targetPosition">Optionally the position this object is located at. Should only be used if there are
    /// multiple objects with the same name in the given <paramref name="scene"/>.</param>
    /// <param name="tolerance">The spatial tolerance when searching for an object by position.</param>
    /// <returns>Whether the object was successfully located and destroyed.</returns>
    protected bool DestroyObject(Scene scene, string name, Vector2? targetPosition = null, float tolerance = 0.1f)
    {
        // Find the object and return immediately if it cannot be found
        var target = FindObject(scene, name, targetPosition, tolerance);
        if (target == null) return false;

        // Destroy the object and return
        Object.Destroy(target);
        var locationText = targetPosition.HasValue ? $" at {targetPosition.Value}" : "";
        Plugin.BepinLogger.LogInfo($"[{SceneName}] Destroyed '{name}'{locationText}.");
        return true;
    }
}
