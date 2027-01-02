using System.Collections.Generic;
using System.IO;
using ElementallisAP.Archipelago;
using ElementallisAP.Enums;
using ElementallisAP.Models;
using HarmonyLib;
using Newtonsoft.Json;
using UnityEngine;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(SaveSystem))]
internal class SaveSystemPatch
{
    /// <summary>
    /// List of events that should be saved immediately on a brand-new save file.
    /// </summary>
    private static readonly string[] InitSaveDataEvents =
    [
        // The entire intro
        "CS_Tutorial_1",
        "CS_Tutorial_2",
        "CS_Elemental_Encounter",
        "CS_Tutorial_3",
        "CS_Tutorial_4",
        "CS_Tutorial_5",
        "CS_Tutorial_7",
        "CS_Initial_1",
        "Tutorial_1",
        "CS_Elemental_Bonding",
        "CS_Initial_2",
        "CS_Initial_2_End",
        "CS_Initial_3",
        "CS_PlayerEquiped",
        "Tutorial_6",
        "CS_Initial_4",
        "CS_Initial_4_Before",
        "CS_Initial_5",
        "CS_Initial_6",
        "CS_Initial_6_End",
        "CS_Initial_7",
        
        // Various Rogentia Volcano cutscenes
        "CS_Volcano_1",
        "CS_Volcano_2",
        
        // Various Fageda Forest cutscenes
        "CS_Forest_1",
        "CS_Forest_2",
        "Elf_Runs_1",
        "Elf_Runs_2",
        "CS_Forest_3",
        "CS_Forest_4",
        
        // Miscellaneous
        "CS_Xan_0",  // The first Xan cutscene when entering the main Fageda Forest road
    ];

    /// <summary>
    /// List of items that should be saved immediately on a brand-new save file.
    /// </summary>
    private static readonly int[] InitSaveDataItems =
    [
        127,  // Armor0 (Normal Clothes)
        128,  // Treebranch (Tree Branch)
        44,   // Sword1 (Iron Sword)
        1,    // Armor1 (Apprentice Armor)
        151,  // WalletUpgrade (Wallet Upgrade)
    ];
    
    /// <summary>
    /// The last AP save data that was saved to disk.
    /// </summary>
    private static string _lastSavedJsonSaveData = string.Empty;
    
    /// <summary>
    /// Retrieves the path to use when saving AP save data to disk.
    /// </summary>
    /// <param name="saveSystem">The instance of the <see cref="SaveSystem"/> used by Elementallis.</param>
    private static string GetAPSaveFilePath(SaveSystem saveSystem)
    {
        return Path.Combine(Application.persistentDataPath, $"playerdata{saveSystem.activeSlot.ToString()}_ap.json");
    }

    [HarmonyPatch("SaveGameData")]
    [HarmonyPrefix]
    private static void SetInitialDetailsOnNewSave(SaveSystem __instance)
    {
        // If the mod is currently disabled or the game itself cannot currently save properly, do nothing
        if (!Plugin.ApplyMod() || !__instance.canSave) return;
        
        // If this is not a new save file, do nothing
        var savePath = GetAPSaveFilePath(__instance);
        if (File.Exists(savePath)) return;
        
        // Modify the PlayerGameData about to be saved with AP specific values
        __instance.playerGameData.activeScene = nameof(ScenesEnum.ForestArea);
        __instance.playerGameData.armorEquiped = 1;  // Armor1 (Apprentice Armor)
        __instance.playerGameData.items = new List<int>(InitSaveDataItems);
        __instance.playerGameData.passedEvents = new List<string>(InitSaveDataEvents);
        __instance.playerGameData.startingPositionIndex = 17;  // Leaving the cabin
        __instance.playerGameData.swordEquiped = 44;  // Sword1 (Iron Sword)
        
        // TODO: Set the UUID for the save data here somewhere as well in ServerData
        Plugin.BepinLogger.LogInfo($"[SaveSystemPatch] Set initial AP data for new save");
    }

    /// <summary>
    /// Write the additional Archipelago slot related data to disk.
    /// </summary>
    /// <param name="saveSystem">The <see cref="SaveSystem"/> instance.</param>
    private static void WriteAPSaveData(SaveSystem saveSystem)
    {
        // Create AP save data object for this slot
        var saveData = new ArchipelagoSaveData
        {
            outputId = ArchipelagoClient.ServerData.SlotData.outputId,
            checkedLocations = new List<long>(ArchipelagoClient.ServerData.CheckedLocations),
            scoutedLocations = ArchipelagoClient.ServerData.ScoutedLocations,
            receivedItemIndex = ArchipelagoClient.ServerData.ReceivedItemIndex,
        };
        var jsonSaveData = JsonConvert.SerializeObject(saveData, Formatting.Indented);
        
        // Save it if it differs from the last save data we saved
        if (jsonSaveData == _lastSavedJsonSaveData) return;
        var savePath = GetAPSaveFilePath(saveSystem);
        File.WriteAllText(savePath, jsonSaveData);
        _lastSavedJsonSaveData = jsonSaveData;
        Plugin.BepinLogger.LogInfo($"[SaveSystemPatch] Saved AP data to {Path.GetFileName(savePath)}");
    }

    /// <summary>
    /// Additionally saves Archipelago slot related data to disk when the game is saved.
    /// </summary>
    /// <param name="__instance">The <see cref="SaveSystem"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPatch("SaveGameData")]
    [HarmonyPostfix]
    private static void SaveAPSaveData(SaveSystem __instance)
    {
        // If the mod is currently disabled or the game itself cannot currently save properly, do nothing
        if (!Plugin.ApplyMod() || !__instance.canSave) return;

        // Check if the AP save data already exists
        var savePath = GetAPSaveFilePath(__instance);
        if (!File.Exists(savePath))
        {
            // If not, then a new save file is being created. Create AP save data and location scouts.
            _lastSavedJsonSaveData = string.Empty;
            ArchipelagoClient.ServerData.ClearSave();
            WriteAPSaveData(__instance);
            Plugin.ArchipelagoClient.ScoutLocationsAsync(() => WriteAPSaveData(__instance));
            return;
        }
        
        // Create AP save data object for this slot
        WriteAPSaveData(__instance);
    }

    /// <summary>
    /// Additionally loads Archipelago slot related data from disk when the game is loaded.
    /// </summary>
    /// <param name="__instance">The <see cref="SaveSystem"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPatch("LoadGameData")]
    [HarmonyPostfix]
    private static void LoadAPSaveData(SaveSystem __instance)
    {
        // If the mod is currently disabled or the game reloads due to a death, do nothing
        if (!Plugin.ApplyMod() || GameManager.instance.deathReload) return;  // TODO: Maybe I should check here if we are connected and refuse to load any AP save file if we are not?
        
        // Try to load the AP save data
        var savePath = GetAPSaveFilePath(__instance);
        var slotHasSave = __instance.playerGameData is { playerName: not null };
        if (!slotHasSave || !File.Exists(savePath)) return;
        
        // Load data from the save data
        var jsonSaveData = File.ReadAllText(savePath);
        var saveData = JsonConvert.DeserializeObject<ArchipelagoSaveData>(jsonSaveData);
        ArchipelagoClient.ServerData.LoadFromSave(saveData);
        _lastSavedJsonSaveData = jsonSaveData;
            
        // Make sure all checked locations have been sent to the multiworld
        Plugin.ArchipelagoClient.SendAllLocations();
        Plugin.ArchipelagoClient.ScoutLocationsAsync(() => WriteAPSaveData(__instance));
        Plugin.BepinLogger.LogInfo($"[SaveSystemPatch] Loaded AP data from {Path.GetFileName(savePath)}");
    }

    /// <summary>
    /// Deletes Archipelago slot related data from disk when the game deletes a save file.
    /// </summary>
    /// <param name="__instance">The <see cref="SaveSystem"/> instance. Provided dynamically by Harmony.</param>
    [HarmonyPatch("DeleteFile")]
    [HarmonyPostfix]
    private static void DeleteAPSaveData(SaveSystem __instance)
    {
        // Try to delete the AP save data
        var savePath = GetAPSaveFilePath(__instance);
        if (!File.Exists(savePath)) return;
        File.Delete(savePath);
        _lastSavedJsonSaveData = string.Empty;
        ArchipelagoClient.ServerData.ClearSave();
        Plugin.BepinLogger.LogInfo($"[SaveSystemPatch] Deleted AP data {Path.GetFileName(savePath)}");
    }
}
