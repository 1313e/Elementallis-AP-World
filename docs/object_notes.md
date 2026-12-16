# Tables
- _InventorySystem_ "InventorySystem":
  - Holds all items the player has plus any equipped items, except elements. This also includes things like the boss containers; journal scraps; sewing kits; keys; etc.
  - Using the `AddItem` method, we can add usable items like consumables to the player.
  - Using the `EquipItem` method, the equipment of the player can be set (armor; sword; shield; gem).
  - Using the `AddCoin` method, the gold of the player can be modified in both direction. The additional boolean states whether the gold amount should stay where it is right now (True) or scroll onto the screen and scroll back after a bit (False). It seems this is used mostly for shops, where the amount is always visible, and thus it should not scroll away.
  - It seems that the number of heart pieces and mana shards can be modified here, but heart containers (those you get from bosses) cannot. Still have to figure out what sets that.
  - Any changes made here are persistent across scenes and even save files.

- _XXXAbility_ "Player":
  - Holds information regarding an element.
  - Setting the `active` attribute to `False` removes that element from the player, but this is not persistent.
    Changing scenes will make it active again if the player should have it, so this must be set from somewhere else.

- _EnergySystem_ "Player":
  - Holds the energy/mana system mechanics of the player, including references to the elements.
  
- _ItemDatabase_ "ItemDabatase": (yes, it is typoed internally)
  - Holds all items registered in the game.


# Things to fix
- If using the rectangle element selection, it seems the game assumes all elements are obtained in order.
  Removing any element from the player simply removes the last element (which would be ether if you have all elements) from the selection box.
  Ether becomes unselectable as well, and the game still allows you to select whatever element was removed.
  Only the rectangle selection is affected; the circular one behaves correctly.