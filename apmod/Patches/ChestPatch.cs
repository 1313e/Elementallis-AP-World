using System;
using ElementallisAP.Enums;
using ElementallisAP.Models;
using ElementallisAP.SceneEdits;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(Chest))]
internal class ChestPatch
{
    /// <summary>
    /// The sprite to use whenever an AP item is picked up.
    /// </summary>
    private static Sprite apSprite = Array.Find(Resources.FindObjectsOfTypeAll<Sprite>(), s => s.name == "heartpiece_animated_0");  // TODO: Replace with an actual AP icon later
    
    /// <summary>
    /// Replaces the reward in a chest with sending an AP location instead, if this chest is marked as an AP location.
    /// </summary>
    /// <param name="__instance">The <see cref="Chest"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPatch("SpawnLootAndTriggerMessage")]
    [HarmonyPrefix]
    private static bool ReplaceRewardWithAPLocation(Chest __instance)
    {
        // If the mod is currently disabled, use vanilla chest reward process
        if (!Plugin.ApplyMod()) return true;
        
        // Check if this chest is an AP location and return immediately if not
        if (!Enum.TryParse<ScenesEnum>(SceneManager.GetActiveScene().name, out var sceneName)) return true;
        if (!SceneEditManager.APLocations.TryGetValue(sceneName, out var sceneLocations)) return true;
        if (!sceneLocations.TryGetValue(new LocationData(LocationTypesEnum.Chest, __instance.index), out var apLocationId)) return true;
        
        // Send the location check to the Archipelago server
        Plugin.BepinLogger.LogInfo($"[ChestPatch] Opened randomized chest '{sceneName}:{__instance.index}' -> Sending location ID {apLocationId}");
        Plugin.ArchipelagoClient.SendLocation(apLocationId);
        
        // Queue the chest open animation (mimics Chest.SpawnLootAndTriggerMessage)
        __instance.animator.enabled = true;
        __instance.lootSpriteRenderer.sprite = apSprite;
        __instance.lootSpriteRenderer.enabled = true;
        __instance.animator.SetTrigger("openImportant");
        
        // Play the pickup sound effect (mimics Chest.SpawnLootAndTriggerMessage)
        SYSManagers.instance.sfxManager.PlayClip(__instance.importantObjectClipName);

        // Stop time for the item pickup (mimics Chest.SpawnLootAndTriggerMessage)
        GameManager.instance.timeScale = 0f;
        Time.timeScale = 0f;
        SCNManagers.instance.player.playerAnimations.anim.updateMode = AnimatorUpdateMode.UnscaledTime;
        
        // Register OnAPDialogEnded callback method for the dialog box closing (mimics Chest.SpawnLootAndTriggerMessage)
        __instance.dialogBox = SCNManagers.instance.menu.GetComponentInChildren<StaticDialogBox>();
        __instance.dialogBox.onDialogEnded -= OnAPDialogEnded;
        __instance.dialogBox.onDialogEnded += OnAPDialogEnded;

        // Trigger the dialog box (mimics Chest.SpawnLootAndTriggerMessage)
        __instance.StartCoroutine(__instance.dialogBox.TriggerDialog(
            DialogManagerPatch.APLocationTag,
            apLocationId.ToString(),
            0.5f,
            false,
            __instance.gameObject
        ));

        // Play the "holding up" animation for the player (mimics Chest.SpawnLootAndTriggerMessage)
        SCNManagers.instance.player.ImportantItem(__instance.lootSpriteRenderer.gameObject, __instance.dialogBox);
        
        // Refresh dungeon map icons if we are in a dungeon (mimics Chest.SpawnLootAndTriggerMessage)
        if (SCNManagers.instance.entityAtlas.dungeonIcons)
        {
            SCNManagers.instance.entityAtlas.dungeonIcons.RefreshIcons();
        }
        
        // Make sure to save that this chest was opened (mimics Chest.SpawnLootAndTriggerMessage) and return
        SYSManagers.instance.saveSystem.SaveState();
        return false;
    }
    
    /// <summary>
    /// Callback method for when the dialog after picking up an AP item ends. Mimics <see cref="Chest.OnDialogEnded"/>.
    /// </summary>
    private static void OnAPDialogEnded(DialogBox dialogBox)
    {
        // Mimic behavior of Chest.OnDialogEnded without any subpaths
        dialogBox.onDialogEnded -= OnAPDialogEnded;
        Time.timeScale = 1f;
        GameManager.instance.timeScale = 1f;
        SCNManagers.instance.player.playerAnimations.anim.updateMode = AnimatorUpdateMode.Normal;
    }
}
