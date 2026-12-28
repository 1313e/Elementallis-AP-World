using System.Linq;
using Archipelago.MultiClient.Net.Models;
using ElementallisAP.Enums;
using ElementallisAP.Models;

namespace ElementallisAP.Archipelago;

internal static class ArchipelagoItemHandler
{
    /// <summary>
    /// Parses the given <paramref name="apItemId"/> to an <see cref="ItemData"/> object.
    /// </summary>
    /// <param name="apItemId">The AP item ID to parse.</param>
    private static ItemData ParseItemId(long apItemId)
    {
        return new ItemData((ItemTypesEnum)(apItemId / 1000), (int)apItemId % 1000);
    }
    
    /// <summary>
    /// Processes items that have been received by the player from the multiworld and grants them to the player.
    /// </summary>
    public static void ProcessReceivedItems()
    {
        // If the player is not connected or is on the title screen, do nothing
        if (!ArchipelagoClient.Authenticated || Plugin.TitleScreenScenes.Contains(GameManager.instance.activeScene)) return;
        
        // If the player currently is not able to receive items, do nothing
        if (!SCNManagers.instance || !SCNManagers.instance.player || !SCNManagers.instance.inventorySystem || !SCNManagers.instance.entityAtlas.sceneSpecificsManager) return;
        
        // Obtain all items received by the player so far and return immediately if there are no items to grant
        var receivedItems = Plugin.ArchipelagoClient.GetAllReceivedItems();
        if (ArchipelagoClient.ServerData.ReceivedItemIndex >= receivedItems.Count) return;
        
        // Grant all items to the player that have not been granted yet
        var needsSaving = false;
        while (ArchipelagoClient.ServerData.ReceivedItemIndex < receivedItems.Count)
        {
            GrantItem(receivedItems[ArchipelagoClient.ServerData.ReceivedItemIndex]);
            ArchipelagoClient.ServerData.ReceivedItemIndex++;
            needsSaving = true;
        }
        
        // If at least one item was received and we can currently save the game, save the game
        if (needsSaving && SYSManagers.instance.saveSystem.canSave)
        {
            SYSManagers.instance.saveSystem.SaveState(false, false);
        }
    }

    /// <summary>
    /// Grants the item corresponding to the given <paramref name="itemInfo"/> to the player.
    /// </summary>
    /// <param name="itemInfo">The info regarding the item to grant.</param>
    private static void GrantItem(ItemInfo itemInfo)
    {
        // Parse the ID of the item to item data
        var itemData = ParseItemId(itemInfo.ItemId);
        Plugin.BepinLogger.LogInfo($"[ArchipelagoItemHandler] Received item ID {itemInfo.ItemId} -> Granting {itemData.ItemType}:{itemData.Value} to inventory");
        
        // Grant the item received to the player
        switch (itemData.ItemType)
        {
            case ItemTypesEnum.Coins:
                SCNManagers.instance.inventorySystem.AddCoin(itemData.Value);
                break;
            default:
                Plugin.BepinLogger.LogWarning($"[ArchipelagoItemHandler] Unknown item type {itemData.ItemType}. Ignoring");
                break;
        }
    }
}
