# Tables
- _InventorySystem_ "InventorySystem":
  - Holds all items the player has plus any equipped items, except elements. This also includes things like the boss containers; journal scraps; sewing kits; keys; etc.
  - Using the `AddItem` method, we can add usable items like consumables to the player.
  - Using the `EquipItem` method, the equipment of the player can be set (armor; sword; shield; gem).
  - Using the `AddCoin` method, the gold of the player can be modified in both directions. The additional boolean states whether the gold amount should stay where it is right now (True) or scroll onto the screen and scroll back after a bit (False). It seems this is used mostly for shops, where the amount is always visible, and thus it should not scroll away.
  - It seems that the number of heart pieces and mana shards can be modified here, but heart containers (those you get from bosses) cannot. Their source-of-truth instead is the corresponding event in `EventLog` (see below).
  - Any changes made here are persistent across scenes and even save files (except for heart containers, as the event is persistent instead).

- _XxxAbility_ "Player":
  - Holds information regarding an element.
  - Setting the `active` attribute to `False` removes that element from the player but this is only persistent if the corresponding event in `EventLog` (see below) is also removed. If the event stays registered, the ability will be given back on scene change.

- _EnergySystem_ "Player":
  - Holds the energy/mana system mechanics of the player, including references to the elements.
  
- _ItemDatabase_ "ItemDabatase": (yes, it is typoed internally)
  - Holds all items registered in the game.

- _SaveSystem_ "SaveSystem":
  - Holds the save data, including the currently loaded save under `playerGameData`.
  - Each scene transition also saves, so it also updates the loaded save.
  - For elements, both the attribute for that element (`xxxAbility`) and its associated event (`XxxRestored`) must be set to True/False and registered/unregistered respectively, for that element to function properly.
    - If the attribute is True, but the event is missing, the player still has the ability upon loading the save. However, they would lose access to it permanently if the `active` attribute of the `XxxAbility` object (see above) were set to False.
    - If the attribute is False, but the event is registered, the `active` attribute of the `XxxAbility` object will simply be set to True and the element functions as intended.
  - Changes here are basically impossible, as its sole purpose is to hold the current save, which cannot be modified.

- _EventLog_ "EventLog":
  - Holds all events/triggers that have happened already.
  - Items that are stored as an event here:
    - Elements (`XxxRestored`)
    - Boss heart containers (`XxxTempleHeartContainer`)
    - Single-purchase items from shops (`XxxHousesBoughtXxx`)
    - Obelisks (`QuickStoneTravelX`)
    - Trial of the Elements tablet fragments (`TabletXxxX`)
  - Each event is string-based.
  - Any changes made here are persistent.

- _GameManager_ "GameManager":
  - Holds various global settings like hero mode; what scene we are currently on; etc.
  - In charge of loading/unloading scenes.
  - TODO: Figure out how to change what it is loading.

# Objects
- Heart Pieces/Mana Shards:
  - Each heart piece/mana shard (named `PU_Heart Piece`/`PU_Mana Shard`) on a map scene has two children; `Child` and `Sparkles`.
  - Under the `Child.HeartPiece`/`Child.ManaShard` component, the `collected` attribute determines if it is collected.
  - Making changes to the `Child.HeartPiece`/`Child.ManaShard` object is persistent.
  - Interestingly enough, when a heart piece/mana shard is collected, it simply deactivates the sparkles; sprite; and collider. Everything else, including the animation of it bouncing, is still calculated, but simply not shown.

- Chests:
  - Each chest (named `INT_Chest`) on a map scene has three components; `Chest`; `Interactable`; and `Deactivable`.
  - Under the `Chest` component, the `opened` attribute determines if it is collected.
  - The contents of a chest can be set in multiple ways:
    - Setting `itemLoot` to an instance of `Loot` allows items of those types to be obtained from the chest. Seems to be used for items that are unique.
    - Setting `itemPickUp` to an instance of `ItemPickUp` (which in itself points to an instance of `Item` under attribute `item`) allows an item to be obtained from the chest. Seems to be used for non-unique items, like potions.
    - The `lootObject` attribute holds the actual `PU` object associated with the item contents of the chest. What this object is depends on which of the other two attributes above is filled:
      - For `itemLoot`, this would be the same object type as would appear in the overworld. This then holds the actual item, which is the same object as under the `itemLoot` attribute.
      - For `itemPickUp`, it is quite similar as for `itemLoot`, but now pointing to an `ItemPickUp` instance.
      - If this attribute is set, but neither of the other two, then it must be an object pointing to an instance of `CoinSpawner`. Opening such a chest simply triggers the coin spawner for chests with coins.
  - Chest contents cannot be modified while loaded.

- Elementadium Ore:
  - Each Elementadium Ore (named `INT_Mineral_Ore`) has the `RedMineral` component.
  - Under this component, the `collected` attribute determines if it is collected.

- Ice Statues
  - Each Ice Statue (named `SlidingColumn`) has the `SlidingColumn` component.
  - The one we do not like in Cales Coast is named `SlidingColumn`, sadly the same name as another one.


# Things to fix
- If using the rectangle element selection, it seems the game assumes all elements are obtained in order.
  Removing any element from the player simply removes the last element (which would be aether if you have all elements) from the selection box.
  Aether becomes unselectable as well, and the game still allows you to select whatever element was removed.
  Only the rectangle selection is affected; the circular one behaves correctly.