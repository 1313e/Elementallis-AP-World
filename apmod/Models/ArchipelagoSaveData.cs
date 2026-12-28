using System;
using System.Collections.Generic;

namespace ElementallisAP.Models;

/// <summary>
/// Model holding data specific to Archipelago that must be stored alongside normal save data.
/// </summary>
[Serializable]
public class ArchipelagoSaveData
{
    /// <summary>
    /// Unique ID that identifies the output generated for this slot.
    /// </summary>
    public string outputId;
    /// <summary>
    /// List of all location IDs already checked by the player in this Archipelago seed.
    /// </summary>
    public List<long> checkedLocations;
    /// <summary>
    /// Dictionary of all scouted locations contained in this world.
    /// </summary>
    public Dictionary<long, ScoutedLocationData> scoutedLocations;
    /// <summary>
    /// Number of items already received by the player in this Archipelago seed.
    /// </summary>
    public int receivedItemIndex;
}
