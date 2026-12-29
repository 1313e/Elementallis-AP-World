using System.Collections.Generic;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(DialogManager))]
internal class DialogManagerPatch
{
    /// <summary>
    /// Tag used whenever an entity has been replaced by an AP location.
    /// </summary>
    internal const string APLocationTag = "AP_LOCATION";
    
    /// <summary>
    /// Tag used whenever an entity has been replaced by an AP item.
    /// </summary>
    internal const string APItemTag = "AP_ITEM";

    /// <summary>
    /// Replaces the sentence lookup with an AP text if the request is for an AP location/item.
    /// </summary>
    /// <param name="npcName">The 'npcName' argument of the original method. Provided dynamically by Harmony.</param>
    /// <param name="id">The 'id' argument of the original method. Provided dynamically by Harmony.</param>
    /// <param name="__result">An object to assign the result of this patch to. Provided dynamically by Harmony.</param>
    /// <returns></returns>
    [HarmonyPatch("SearchSentences")]
    [HarmonyPrefix]
    private static bool ReplaceSentencesWithAPSentences(string npcName, string id, ref List<string> __result)
    {
        // If given npcName is not the AP entity tag, use vanilla sentences search
        if (npcName != APLocationTag && npcName != APItemTag) return true;
        
        // If the given id is exactly "Tip" (used by Elementallis to show additional info on a new item), return nothing
        if (id == "Tip")
        {
            __result = [];
            return false;
        }

        // Depending on whether a location or an item was requested, act accordingly
        switch (npcName)
        {
            case APLocationTag:
                // Try parsing the given id to an AP location ID and return its location text
                if (long.TryParse(id, out var apLocationId))
                {
                    __result = [Plugin.ArchipelagoClient.GetLocationText(apLocationId)];
                    break;
                }
        
                // If we are still here, we could not parse the ID back to a location ID, so fall back to a default text
                Plugin.BepinLogger.LogWarning($"[DialogManagerPatch] Invalid AP location ID passed to dialog: '{id}'");
                __result = ["You found an AP Item!"];
                break;
            case APItemTag:
                // Try parsing the given id to an AP item ID and return its item text
                if (long.TryParse(id, out var apItemId))
                {
                    __result = [Plugin.ArchipelagoClient.GetItemText(apItemId)];
                    break;
                }
                
                // If we are still here, we could not parse the ID back to an item ID, so fall back to a default text
                Plugin.BepinLogger.LogWarning($"[DialogManagerPatch] Invalid AP item ID passed to dialog: '{id}'");
                __result = ["You received an AP Item!"];
                break;
        }
        return false;
    }
}
