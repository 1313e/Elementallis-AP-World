using System;
using Archipelago.MultiClient.Net.Enums;

namespace ElementallisAP.Models;

/// <summary>
/// Model holding scouted location data.
/// </summary>
[Serializable]
public class ScoutedLocationData
{
    /// <summary>
    /// The ID of the receiving player.
    /// </summary>
    public int playerId;
    /// <summary>
    /// The name of the receiving player.
    /// </summary>
    public string playerName;
    /// <summary>
    /// The name of the item to send to the receiving player.
    /// </summary>
    public string itemName;
    /// <summary>
    /// The classification of the item to send.
    /// </summary>
    public ItemFlags itemFlags;
}
