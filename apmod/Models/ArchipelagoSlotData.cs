using System;

namespace ElementallisAP.Models;

/// <summary>
/// Model holding data specific to the connected Archipelago slot.
/// </summary>
[Serializable]
public class ArchipelagoSlotData
{
    /// <summary>
    /// Unique ID that identifies the output generated for this slot.
    /// </summary>
    public string outputId = "";
}
