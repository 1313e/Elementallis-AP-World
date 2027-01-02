using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ElementallisAP.Archipelago;
using ElementallisAP.Enums;
using ElementallisAP.Models;
using ElementallisAP.SceneEdits;
using ElementallisAP.Utils;
using HarmonyLib;
using UnityEngine;

namespace ElementallisAP.Patches;

internal static class WispClasses
{
    /// <summary>
    /// Dictionary holding the different wisp classes plus the names of the methods they use.
    /// </summary>
    public static readonly Dictionary<Type, WispMethodData> Data = new()
    {
        [typeof(Wisp)] = new WispMethodData("Update", "IluminateFires", "IluminateFiresInmediately", "torches"),
        [typeof(WispNature)] = new WispMethodData("OnTriggerEnter2D", "IluminateFires", "IluminateFiresInmediately", "firetorches"),
        [typeof(WispIce)] = new WispMethodData("OnTriggerEnter2D", "IluminateFires", "IluminateFiresInmediately", "firetorches"),
        [typeof(WispWater)] = new WispMethodData("Update", "FillPools", "IluminateFiresInmediately", "firetorches"),
        [typeof(WispEarth)] = new WispMethodData("Update", "IlluminateFires", "IluminateFiresInmediately", "firetorches"),
        [typeof(WispWind)] = new WispMethodData("Update", "IlluminateFires", "IluminateFiresInmediately", "firetorches"),
        [typeof(WispLightning)] = new WispMethodData("Update", "IluminateFires", "IluminateFiresInmediately", "torches"),
    };
}


internal class WispTouchOverride : MonoBehaviour
{
    /// <summary>
    /// The wisp this override is attached to.
    /// </summary>
    private MonoBehaviour _wisp;

    public void Awake()
    {
        _wisp = GetComponent<MonoBehaviour>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // If the wisp has already been collected, return immediately
        if (!_wisp) return;
        
        // If something else than the player is touching the wisp, return immediately as well
        if (!collision.GetComponentInParent<PlayerController>()) return;

        // Create a Harmony Traverse of the wisp
        var wispTraverse = Traverse.Create(_wisp);
        
        // If the torches in the room of the wisp are already (being) lit, do nothing
        if (wispTraverse.Field<bool>("lightningTorches").Value) return;

        // Light the torches in the room of the wisp
        wispTraverse.Field<bool>("lightningTorches").Value = true;

        // Enable the animator if not enabled already
        var animator = wispTraverse.Field<Animator>("anim").Value;
        if (animator)
        {
            animator.enabled = false;
        }

        // Start the process of lightning all the torches
        _wisp.StartCoroutine((IEnumerator)wispTraverse.Method(WispClasses.Data[_wisp.GetType()].LightTorchesMethodName).GetValue());
    }
}


[HarmonyPatch]
internal class WispStartPatch
{
    /// <summary>
    /// Returns all method definitions named 'Start' of all wisp classes.
    /// </summary>
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods() =>
        WispClasses.Data.Keys.Select(t => AccessTools.DeclaredMethod(t, "Start")).Where(m => m != null);

    /// <summary>
    /// Replaces the 'Start' method with a version that uses the checked locations instead of events for its decision
    /// flow. Also replaces the wisp's sprite with the AP sprite.
    /// </summary>
    /// <param name="__instance">The <see cref="MonoBehaviour"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPrefix]
    private static bool ReplaceStart(MonoBehaviour __instance)
    {
        // If the mod is currently disabled, do nothing
        if (!Plugin.ApplyMod()) return true;
        
        // Check if this wisp is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(__instance.gameObject.scene.name, out var sceneName)) return true;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return true;
        if (!sceneLocations.TryGetValue(new LocationData(LocationTypesEnum.Wisp), out var apLocationId))
            return true;

        // Create a Harmony Traverse of the wisp
        var wispTraverse = Traverse.Create(__instance);

        // Set the animator and element on the wisp (I do not know why this is needed, but all Wisp classes do it)
        SCNManagers.instance.menu.element = wispTraverse.Field<string>("elementName").Value;;
        wispTraverse.Field<Animator>("anim").Value = __instance.GetComponent<Animator>();

        // If this wisp has already been collected, light all torches immediately and return
        if (ArchipelagoClient.ServerData.CheckedLocations.Contains(apLocationId))
        {
            wispTraverse.Method(WispClasses.Data[__instance.GetType()].LightTorchesImmediatelyMethodName).GetValue();
            UnityEngine.Object.Destroy(__instance.gameObject);
            return false;
        }

        // Override the sprite of the wisp with the APSprite
        var spriteRenderer = wispTraverse.Field<SpriteRenderer>("spriteRenderer").Value;
        var spriteOverride = spriteRenderer.gameObject.GetComponent<SpriteOverride>() ?? spriteRenderer.gameObject.AddComponent<SpriteOverride>();
        spriteOverride.Initialize(Plugin.APSprite);
        Plugin.BepinLogger.LogInfo($"[{sceneName}] Replaced sprite for '{__instance.name}' with AP sprite.");

        // Do not execute the original method
        return false;
    }
}


[HarmonyPatch]
internal class WispElementTriggerPatch
{
    /// <summary>
    /// Returns all method definitions named 'Update' (or equivalent) of all wisp classes.
    /// </summary>
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods() =>
        WispClasses.Data.Keys.Select(t => AccessTools.DeclaredMethod(t, WispClasses.Data[t].UpdateMethodName)).Where(m => m != null);

    /// <summary>
    /// Skip whatever method the wisp class uses for checking if the temple's element was used against the wisp.
    /// </summary>
    /// <param name="__instance">The <see cref="MonoBehaviour"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPrefix]
    private static bool SkipElementCheck(MonoBehaviour __instance)
    {
        // If the mod is currently disabled, do nothing
        if (!Plugin.ApplyMod()) return true;
        
        // Check if this wisp is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(__instance.gameObject.scene.name, out var sceneName)) return true;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return true;
        return !sceneLocations.ContainsKey(new LocationData(LocationTypesEnum.Wisp));
    }
}


[HarmonyPatch]
internal class WispOnShrinePatch
{
    /// <summary>
    /// Returns all method definitions named 'WispOnShrine' of all wisp classes.
    /// </summary>
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods() =>
        WispClasses.Data.Keys.Select(t => AccessTools.DeclaredMethod(t, "WispOnShrine")).Where(m => m != null);

    /// <summary>
    /// Adds a touch trigger to the wisp to allow for collection once it sits on the shrine.
    /// </summary>
    /// <param name="__instance">The <see cref="MonoBehaviour"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPostfix]
    private static void AddTouchTrigger(MonoBehaviour __instance)
    {
        // If the mod is currently disabled, do nothing
        if (!Plugin.ApplyMod()) return;
        
        // Check if this wisp is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(__instance.gameObject.scene.name, out var sceneName)) return;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return;
        if (!sceneLocations.ContainsKey(new LocationData(LocationTypesEnum.Wisp))) return;

        // Create a Harmony Traverse of the wisp
        var wispTraverse = Traverse.Create(__instance);

        // The wisp in the Fire Temple (class: Wisp) uses a 'flammable' field to trigger the cutscene. Remove this property
        if (wispTraverse.Field("flammable").FieldExists())
        {
            var flammable = wispTraverse.Field<Component>("flammable").Value;
            flammable.gameObject.SetActive(false);
        }

        // Move the wisp to the 'Solid' layer to allow it to be touched by the player
        __instance.gameObject.layer = LayerMask.NameToLayer("Solid");
        
        // Add a box collider to the wisp
        var collider = __instance.gameObject.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(1.2f, 1.2f);
        collider.enabled = true;
        collider.isTrigger = true;

        // Add a touch trigger to the wisp
        _ = __instance.gameObject.GetComponent<WispTouchOverride>() ?? __instance.gameObject.AddComponent<WispTouchOverride>();
        Plugin.BepinLogger.LogInfo($"[{sceneName}] Replaced collider for '{__instance.name}' with touch collider.");
    }
}


[HarmonyPatch]
internal class WispLightingTorchesPatch
{
    /// <summary>
    /// Returns all method definitions named 'LightTorches' (or equivalent) of all wisp classes.
    /// </summary>
    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods() =>
        WispClasses.Data.Keys.Select(t => AccessTools.DeclaredMethod(t, WispClasses.Data[t].LightTorchesMethodName)).Where(m => m != null);

    /// <summary>
    /// Replaces the 'LightTorches' (or equivalent) method with a version that sends an AP location instead of storing
    /// an event, if the wisp is marked as an AP location.
    /// </summary>
    /// <param name="__instance">The <see cref="MonoBehaviour"/> instance. Provided dynamically by Harmony.</param>
    /// <param name="__result">An object to assign the result of this patch to. Provided dynamically by Harmony.</param>
    /// <returns></returns>
    [HarmonyPrefix]
    private static bool ReplaceLightTorches(MonoBehaviour __instance, ref IEnumerator __result)
    {
        // If the mod is currently disabled, do nothing
        if (!Plugin.ApplyMod()) return true;
        
        // Check if this wisp is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(__instance.gameObject.scene.name, out var sceneName)) return true;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return true;
        if (!sceneLocations.TryGetValue(new LocationData(LocationTypesEnum.Wisp), out var apLocationId))
            return true;

        // Create a Harmony Traverse of the wisp
        var wispTraverse = Traverse.Create(__instance);

        // Create a new LightTorches cutscene to play for Unity
        __result = LightTorchesOverride(__instance.GetType(), wispTraverse, sceneName, apLocationId);
        return false;
    }

    /// <summary>
    /// Returns a new 'LightTorches' cutscene for Unity to play when the wisp is collected.
    /// </summary>
    /// <param name="wispType">The class type of the wisp.</param>
    /// <param name="wispTraverse">The Harmony <see cref="Traverse"/> of the instance of this wisp.</param>
    /// <param name="sceneName">The name of the scene where this cutscene will be played.</param>
    /// <param name="apLocationId">The AP location ID to send as a location when this cutscene finishes.</param>
    private static IEnumerator LightTorchesOverride(Type wispType, Traverse wispTraverse, ScenesEnum sceneName, long apLocationId)
    {
        // Play the sound effect associated with collecting the wisp in vanilla
        SYSManagers.instance.sfxManager.PlayClip(wispTraverse.Field<string>("semisolvedClipName").Value);
        
        // Disable all input by the player during the cutscene
        Inputs.instance.SetInputs(false, WispClasses.Data[wispType].LightTorchesMethodName, "ElementallisAP");

        // Light all ground torches
        foreach (var torch in wispTraverse.Field<Torch[]>(WispClasses.Data[wispType].TorchesFieldName).Value)
        {
            torch.Lit();
            yield return new WaitForSeconds(0.5f);
        }

        // Light all wall torches
        foreach (var wallTorch in wispTraverse.Field<WallTorch[]>("wallTorches").Value)
        {
            wallTorch.Lit();
            yield return new WaitForSeconds(0.5f);
        }
        yield return new WaitForSeconds(0.5f);

        // Send the location check to the Archipelago server
        Plugin.BepinLogger.LogInfo($"[WispPatch] Picked up randomized wisp '{sceneName}:{0}' -> Sending location ID {apLocationId}");
        Plugin.ArchipelagoClient.SendLocation(apLocationId);
        
        // Disable the sprite of the wisp
        var spriteRenderer = wispTraverse.Field<SpriteRenderer>("spriteRenderer").Value;
        spriteRenderer.gameObject.SetActive(false);

        // Define additional OnDialogEnded callback method that triggers the 'LoadSceneAfterAWhile' method
        void OnAPWispDialogEnded(DialogBox box)
        {
            box.onDialogEnded -= OnAPWispDialogEnded;
            Inputs.instance.inputCanBeActivated = false;
            Inputs.instance.SetInputs(false, "OnAPWispDialogEnded", "ElementallisAP");
            SCNManagers.instance.StartCoroutine((IEnumerator)wispTraverse.Method("LoadSceneAfterAWhile").GetValue());
        }

        // Register the additional callback method
        var dialogBox = SCNManagers.instance.menu.GetComponentInChildren<StaticDialogBox>();
        dialogBox.onDialogEnded -= OnAPWispDialogEnded;
        dialogBox.onDialogEnded += OnAPWispDialogEnded;
        
        // Trigger item sent animation
        Plugin.TriggerImportantItemAnimation(apLocationId, true);
        
        // Make sure to save that this item was collected
        SYSManagers.instance.saveSystem.SaveState();
    }
}
