using System.Collections.Generic;
using HarmonyLib;

namespace ElementallisAP.Patches;

[HarmonyPatch(typeof(DialogManager))]
internal class DialogManagerPatch
{
    /// <summary>
    /// Tag used whenever an item/entity has been replaced by an AP location.
    /// </summary>
    internal const string APEntityTag = "AP_ITEM";

    /// <summary>
    /// Replaces the sentence lookup with an AP item pickup text if the request is for an AP item.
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
        if (npcName != APEntityTag) return true;
        
        // If the given id is exactly "Tip" (used by Elementallis to show additional info on a new item), return nothing
        if (id == "Tip")
        {
            __result = [];
            return false;
        }
        
        // Try parsing the given id to an AP location ID and return its location text
        if (long.TryParse(id, out var apLocationId))
        {
            __result = [GetLocationText(apLocationId)];
            return false;
        }
        
        // If we are still here, we could not parse the ID back to a location ID, so fall back to a default text
        Plugin.BepinLogger.LogWarning($"[DialogManagerPatch] Invalid AP location ID passed to dialog: '{id}'");
        __result = ["You found an AP Item!"];
        return false;
    }
    
    /// <summary>
    /// Retrieves the text to use for an AP location.
    /// </summary>
    /// <param name="apLocationId">The ID of the AP location to retrieve the location text for.</param>
    /// <returns></returns>
    private static string GetLocationText(long apLocationId)
    {
        return $"You found an AP Item! (Location {apLocationId})";  // TODO: Replace with actual scouted locations later
    }
}
