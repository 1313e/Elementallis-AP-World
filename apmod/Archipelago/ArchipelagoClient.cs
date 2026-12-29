using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Packets;
using ElementallisAP.Models;

namespace ElementallisAP.Archipelago;

public class ArchipelagoClient
{
    public const string APVersion = "0.6.8";
    private const string Game = "Elementallis";

    public static bool Authenticated;
    private bool attemptingConnection;

    public static ArchipelagoData ServerData = new();
    private DeathLinkHandler DeathLinkHandler;
    private ArchipelagoSession session;

    /// <summary>
    /// call to connect to an Archipelago session. Connection info should already be set up on ServerData
    /// </summary>
    /// <returns></returns>
    public void Connect()
    {
        if (Authenticated || attemptingConnection) return;

        try
        {
            session = ArchipelagoSessionFactory.CreateSession(ServerData.Uri);
            SetupSession();
        }
        catch (Exception e)
        {
            Plugin.BepinLogger.LogError(e);
        }

        TryConnect();
    }

    /// <summary>
    /// add handlers for Archipelago events
    /// </summary>
    private void SetupSession()
    {
        session.MessageLog.OnMessageReceived += message => ArchipelagoConsole.LogMessage(message.ToString());
        session.Socket.ErrorReceived += OnSessionErrorReceived;
        session.Socket.SocketClosed += OnSessionSocketClosed;
    }

    /// <summary>
    /// attempt to connect to the server with our connection info
    /// </summary>
    private void TryConnect()
    {
        try
        {
            // it's safe to thread this function call but unity notoriously hates threading so do not use excessively
            ThreadPool.QueueUserWorkItem(
                _ => HandleConnectResult(
                    session.TryConnectAndLogin(
                        Game,
                        ServerData.SlotName,
                        ItemsHandlingFlags.AllItems,
                        new Version(APVersion),
                        password: ServerData.Password,
                        requestSlotData: ServerData.NeedSlotData
                    )));
        }
        catch (Exception e)
        {
            Plugin.BepinLogger.LogError(e);
            HandleConnectResult(new LoginFailure(e.ToString()));
            attemptingConnection = false;
        }
    }

    /// <summary>
    /// handle the connection result and do things
    /// </summary>
    /// <param name="result"></param>
    private void HandleConnectResult(LoginResult result)
    {
        string outText;
        if (result.Successful)
        {
            var success = (LoginSuccessful)result;

            ServerData.SetupSession(session, success.SlotData);
            Authenticated = true;

            DeathLinkHandler = new(session.CreateDeathLinkService(), ServerData.SlotName);
            session.Locations.CompleteLocationChecksAsync(ServerData.CheckedLocations.ToArray());
            outText = $"Successfully connected to {ServerData.Uri} as {ServerData.SlotName}!";
        }
        else
        {
            var failure = (LoginFailure)result;
            outText = $"Failed to connect to {ServerData.Uri} as {ServerData.SlotName}.";
            outText = failure.Errors.Aggregate(outText, (current, error) => current + $"\n    {error}");

            Authenticated = false;
            Disconnect();
        }

        ArchipelagoConsole.LogMessage(outText);
        attemptingConnection = false;
    }

    /// <summary>
    /// something went wrong, or we need to properly disconnect from the server. cleanup and re null our session
    /// </summary>
    public void Disconnect()
    {
        Plugin.BepinLogger.LogDebug("disconnecting from server...");
        session?.Socket.DisconnectAsync();
        session = null;
        Authenticated = false;
    }

    public void SendConsoleMessage(string message)
    {
        session.Socket.SendPacketAsync(new SayPacket { Text = message });
    }

    /// <summary>
    /// something went wrong with our socket connection
    /// </summary>
    /// <param name="e">thrown exception from our socket</param>
    /// <param name="message">message received from the server</param>
    private void OnSessionErrorReceived(Exception e, string message)
    {
        Plugin.BepinLogger.LogError(e);
        ArchipelagoConsole.LogMessage(message);
    }

    /// <summary>
    /// something went wrong closing our connection. disconnect and clean up
    /// </summary>
    /// <param name="reason"></param>
    private void OnSessionSocketClosed(string reason)
    {
        Plugin.BepinLogger.LogError($"Connection to Archipelago lost: {reason}");
        Disconnect();
    }

    /// <summary>
    /// Returns all items received by the player from the multiworld so far.
    /// </summary>
    /// <returns></returns>
    public ReadOnlyCollection<ItemInfo> GetAllReceivedItems()
    {
        return session.Items.AllItemsReceived;
    }
    
    /// <summary>
    /// Asynchronously scouts all locations that are available in this world.
    /// </summary>
    /// <param name="onComplete">Callback to invoke if location scouts finish successfully.</param>
    public async void ScoutLocationsAsync(Action onComplete = null)
    {
        try
        {
            // If we are not authenticated, we cannot scout locations
            if (!Authenticated) return;
        
            // If we have already scouted locations, no point doing it again
            if (ServerData.ScoutedLocations.Count > 0) return;
            
            // Eagerly scout all registered locations in this seed
            var scoutedLocations = await session.Locations.ScoutLocationsAsync(false, session.Locations.AllLocations.ToArray());
        
            // Process them
            var scoutedLocationData = new Dictionary<long, ScoutedLocationData>();
            foreach (var scoutedLocation in scoutedLocations)
            {
                scoutedLocationData[scoutedLocation.Key] = new ScoutedLocationData
                {
                    playerId = scoutedLocation.Value.Player.Slot,
                    playerName = scoutedLocation.Value.Player.Name,
                    itemName = scoutedLocation.Value.ItemDisplayName,
                    itemFlags = scoutedLocation.Value.Flags,
                };
            }
            ServerData.ScoutedLocations = scoutedLocationData;
            
            // If a completion callback was defined, invoke it
            onComplete?.Invoke();
        }
        catch (Exception e)
        {
            Plugin.BepinLogger.LogError("[ScoutLocationsAsync] " + e);
        }
    }

    /// <summary>
    /// Sends the AP location with the given <paramref name="apLocationId"/> to the multiworld.
    /// </summary>
    /// <param name="apLocationId">The ID of the location to send.</param>
    public void SendLocation(long apLocationId)
    {
        ServerData.CheckedLocations.Add(apLocationId);
        if (Authenticated)
        {
            session.Locations.CompleteLocationChecksAsync(apLocationId);
        }
    }

    /// <summary>
    /// Sends all currently checked AP locations to the multiworld.
    /// </summary>
    public void SendAllLocations()
    {
        if (Authenticated)
        {
            session.Locations.CompleteLocationChecksAsync(ServerData.CheckedLocations.ToArray());
        }
    }
    
    /// <summary>
    /// Retrieves the text to use for an AP location.
    /// </summary>
    /// <param name="apLocationId">The ID of the AP location to retrieve the location text for.</param>
    /// <returns>The text to display for this location.</returns>
    public string GetLocationText(long apLocationId)
    {
        // If for whatever reason this AP location ID does not exist, use a generic fallback message
        if (!ServerData.ScoutedLocations.TryGetValue(apLocationId, out var scoutedItem))
            return $"You found an AP Item! (Location {apLocationId})";
        
        // Get player plus item name, and return it as a formatted string
        var playerName = scoutedItem.playerId == ServerData.SlotId ? "your" : $"{scoutedItem.playerName}'s";
        return $"You found {playerName} {scoutedItem.itemName}!";
    }
    
    /// <summary>
    /// Retrieves the text to use for an AP item.
    /// </summary>
    /// <param name="apItemId">The ID of the AP item to retrieve the item text for.</param>
    /// <returns>The text to display for this item.</returns>
    public string GetItemText(long apItemId)
    {
        return !Authenticated ? $"You received an AP Item (Item {apItemId})!" : $"You received a/an {session.Items.GetItemName(apItemId)}!";
    }
}
