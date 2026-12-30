using System;
using System.Collections.Generic;
using System.Linq;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using ElementallisAP.Enums;
using ElementallisAP.Models;
using ElementallisAP.Patches;
using UnityEngine;

namespace ElementallisAP.Archipelago;

internal static class ArchipelagoItemHandler
{
    /// <summary>
    /// Dict of all elements and their corresponding event.
    /// </summary>
    private static readonly Dictionary<ElementsEnum, string> ElementEvents = new()
    {
        [ElementsEnum.Fire] = "RestoredFire",
        [ElementsEnum.Nature] = "RestoredNature",
        [ElementsEnum.Ice] = "RestoredIce",
        [ElementsEnum.Water] = "RestoredWater",
        [ElementsEnum.Earth] = "RestoredEarth",
        [ElementsEnum.Wind] = "RestoredWind",
        [ElementsEnum.Lightning] = "RestoredLightning",
        [ElementsEnum.Ether] = "CS_Academy_8_End",
    };

    /// <summary>
    /// List of all heart container events.
    /// </summary>
    private static readonly string[] HeartContainerEvents =
    [
        "FireTempleHeartContainer",
        "NatureTempleHeartContainer",
        "IceTempleHeartContainer",
        "WaterTempleHeartContainer",
        "EarthTempleHeartContainer",
        "WindTempleHeartContainer",
        "LightningTempleHeartContainer",
        "TrainingTempleHeartContainer",
    ];
    
    /// <summary>
    /// Parses the given <paramref name="apItemId"/> to an <see cref="ItemData"/> object.
    /// </summary>
    /// <param name="apItemId">The AP item ID to parse.</param>
    private static ItemData ParseItemId(long apItemId)
    {
        return new ItemData((ItemTypesEnum)(apItemId / 10000), (int)apItemId % 10000);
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
        var energySystem = SCNManagers.instance.player.energySystem;
        var eventLog = SCNManagers.instance.eventLog;
        var healthSystem = SCNManagers.instance.player.healthSystem as PlayerHealthSystem;
        var inventorySystem = SCNManagers.instance.inventorySystem;
        var itemDatabase = ItemDatabase.instance;
        switch (itemData.ItemType)
        {
            case ItemTypesEnum.Armor:
                var armorItem = itemDatabase.GetItem(!inventorySystem.HasItem(2) ? 2 : 3);
                inventorySystem.Add(armorItem);
                inventorySystem.EquipItem(armorItem.GetType(), armorItem);
                break;
            case ItemTypesEnum.Coins:
                inventorySystem.AddCoin(itemData.Value);
                break;
            case ItemTypesEnum.Consumable:
                if (inventorySystem.inventorySlots + 2 > inventorySystem.consumableItems.Count)
                {
                    inventorySystem.Add(itemDatabase.GetItem(itemData.Value));
                }
                break;
            case ItemTypesEnum.Element:
                // Enable the element given to the player
                var hasAnyElements = energySystem.HasAbilities();
                foreach (var element in energySystem.availableAbilities)
                {
                    if (element.abilityIndex != itemData.Value) continue;
                    eventLog.AddEvent(ElementEvents[(ElementsEnum)itemData.Value]);
                    element.active = true;
                    break;
                }

                // If this is the first element the player gets, equip it (which also enables the energy bar)
                if (!hasAnyElements)
                {
                    energySystem.SetActiveAbility(itemData.Value);
                }
                break;
            case ItemTypesEnum.Gem:
            case ItemTypesEnum.Item:
            case ItemTypesEnum.Journal:
            case ItemTypesEnum.Ore:
            case ItemTypesEnum.Story:
            case ItemTypesEnum.TempleScroll:
                inventorySystem.Add(itemDatabase.GetItem(itemData.Value));
                break;
            case ItemTypesEnum.HeartContainer:
                eventLog.AddEvent(HeartContainerEvents[eventLog.CountHeartContainers()]);
                inventorySystem.heartContainers++;
                healthSystem.UpdateHealth();
                healthSystem.ReplenishHealth();
                break;
            case ItemTypesEnum.HeartPiece:
                inventorySystem.IncreaseHeartPieces();
                healthSystem.UpdateHealth();
                healthSystem.ReplenishHealth();
                break;
            case ItemTypesEnum.ManaShard:
                inventorySystem.IncreaseManaShards();
                energySystem.AdjustEnergyBecauseOfShards();
                energySystem.ReplenishEnergy();
                break;
            case ItemTypesEnum.Shield:
                var shieldItem = itemDatabase.GetItem(42);
                inventorySystem.Add(shieldItem);
                inventorySystem.EquipItem(shieldItem.GetType(), shieldItem);
                break;
            case ItemTypesEnum.Sword:
                var swordItem = itemDatabase.GetItem(!inventorySystem.HasItem(45) ? 45 : 450);
                inventorySystem.Add(swordItem);
                inventorySystem.EquipItem(swordItem.GetType(), swordItem);
                break;
            case ItemTypesEnum.TabletFragment:
                var elementName = ((ElementsEnum)itemData.Value).ToString();
                for (var i = 1; i < 5; i++)
                {
                    if (eventLog.HasEventHappened($"Tablet{elementName}{i}")) continue;
                    eventLog.AddEvent($"Tablet{elementName}{i}");
                    eventLog.AddEvent($"Tablet{i}Placed{elementName}");
                    break;
                }
                break;
            default:
                Plugin.BepinLogger.LogWarning($"[ArchipelagoItemHandler] Unknown item type {itemData.ItemType}. Ignoring");
                return;
        }
        
        // If this item is not flagged as progression, we do not want a text box
        if (!itemInfo.Flags.HasFlag(ItemFlags.Advancement)) return;
        
        // Play sound effect for an important item
        SYSManagers.instance.sfxManager.PlayClip("ImportantItem");
            
        // Stop time for the text box
        GameManager.instance.timeScale = 0f;
        Time.timeScale = 0f;
        SCNManagers.instance.player.playerAnimations.anim.updateMode = AnimatorUpdateMode.UnscaledTime;
            
        // Register OnAPDialogEnded callback method for the dialog box closing
        var dialogBox = SCNManagers.instance.menu.GetComponentInChildren<StaticDialogBox>();
        dialogBox.onDialogEnded -= OnAPDialogEnded;
        dialogBox.onDialogEnded += OnAPDialogEnded;

        // Trigger the dialog box
        SCNManagers.instance.StartCoroutine(dialogBox.TriggerDialog(
            DialogManagerPatch.APItemTag,
            itemInfo.ItemId.ToString(),
            0f
        ));
    }
    
    /// <summary>
    /// Callback method for when the dialog after receiving an AP item ends.
    /// </summary>
    private static void OnAPDialogEnded(DialogBox dialogBox)
    {
        // Simply resume gameplay like normal when dialog box closes
        dialogBox.onDialogEnded -= OnAPDialogEnded;
        Time.timeScale = 1f;
        GameManager.instance.timeScale = 1f;
        SCNManagers.instance.player.playerAnimations.anim.updateMode = AnimatorUpdateMode.Normal;
    }
}
