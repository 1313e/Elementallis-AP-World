using System;
using System.Collections.Generic;

namespace ElementallisAP.Models;

/// <summary>
/// Model holding data specific to Archipelago that must be stored alongside normal save data.
/// </summary>
[Serializable]
public class ArchipelagoSaveData
{
    // TODO: Add output UUID, similar to Civ V, such that existing save files cannot connect to different rooms
    /// <summary>
    /// List of all location IDs already checked by the player in this Archipelago seed.
    /// </summary>
    public List<long> checkedLocations = new();
    /// <summary>
    /// Dictionary of all scouted locations contained in this world.
    /// </summary>
    public Dictionary<long, ScoutedLocationData> scoutedLocations = new();
    /// <summary>
    /// Number of items already received by the player in this Archipelago seed.
    /// </summary>
    public int receivedItemIndex = 0;
}
