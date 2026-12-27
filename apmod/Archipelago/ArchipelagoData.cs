using System;
using System.Collections.Generic;
using System.Linq;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Models;
using ElementallisAP.Models;
using Newtonsoft.Json;

namespace ElementallisAP.Archipelago;

public class ArchipelagoData
{
    public string Uri;
    public string SlotName;
    public int SlotId;
    public string Password;
    public int ReceivedItemIndex;

    public HashSet<long> CheckedLocations;

    public Dictionary<string, object> SlotData;

    public Dictionary<long, ScoutedLocationData> ScoutedLocations;

    public bool NeedSlotData => SlotData == null;

    public ArchipelagoData()
    {
        Uri = "localhost";
        SlotName = "Player1";
        CheckedLocations = new();
        ScoutedLocations = new();
    }

    public ArchipelagoData(string uri, string slotName, string password)
    {
        Uri = uri;
        SlotName = slotName;
        Password = password;
        CheckedLocations = new();
        ScoutedLocations = new();
    }

    /// <summary>
    /// Set up the AP data using the given `session`.
    /// </summary>
    /// <param name="session">The current session</param>
    /// <param name="roomSlotData">slot data of your slot from the room</param>
    public void SetupSession(ArchipelagoSession session, Dictionary<string, object> roomSlotData)
    {
        // Store all the data we need from this session
        SlotId = session.ConnectionInfo.Slot;
        SlotData = roomSlotData;
    }

    /// <summary>
    /// Loads the given AP `saveData` from a save file into this data object.
    /// </summary>
    /// <param name="saveData">The <see cref="ArchipelagoSaveData"/> to load.</param>
    public void LoadFromSave(ArchipelagoSaveData saveData)
    {
        CheckedLocations = new HashSet<long>(saveData.checkedLocations);
        ScoutedLocations = saveData.scoutedLocations;
        ReceivedItemIndex = saveData.receivedItemIndex;
    }

    /// <summary>
    /// returns the object as a json string to be written to a file which you can then load
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }
}
