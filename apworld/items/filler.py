# %% IMPORTS
from BaseClasses import ItemClassification

from .core import ElementallisFillerItemData
from ..enums import ElementallisItemTypes

# All declaration
__all__ = [
    "ARMOR_POTIONS",
    "COIN_ITEMS",
    "DEFENSE_POTIONS",
    "EXTRA_HEART_POTIONS",
    "HEALTH_POTIONS",
    "MANA_POTIONS",
]


# %% ITEM DECLARATIONS
# TODO: Set the weights
ARMOR_POTIONS = [
    ElementallisFillerItemData(
        name="Small Attack Potion",
        type=ElementallisItemTypes.consumable,
        value=95,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="Large Attack Potion",
        type=ElementallisItemTypes.consumable,
        value=97,
        classification=ItemClassification.filler,
        weight=1,
    ),
]
"List of all armor potions"


COIN_ITEMS = [
    ElementallisFillerItemData(
        name="5 Coins",
        type=ElementallisItemTypes.coins,
        value=5,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="10 Coins",
        type=ElementallisItemTypes.coins,
        value=10,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="20 Coins",
        type=ElementallisItemTypes.coins,
        value=20,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="50 Coins",
        type=ElementallisItemTypes.coins,
        value=50,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="100 Coins",
        type=ElementallisItemTypes.coins,
        value=100,
        classification=ItemClassification.filler,
        weight=1,
    )
]
"List of all coin items"


DEFENSE_POTIONS = [
    ElementallisFillerItemData(
        name="Small Defense Potion",
        type=ElementallisItemTypes.consumable,
        value=96,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="Large Defense Potion",
        type=ElementallisItemTypes.consumable,
        value=98,
        classification=ItemClassification.filler,
        weight=1,
    ),
]
"List of all defense potions"


# TODO: It seems the game has several bugs related to extra hearts. Fix these first before enabling these items
EXTRA_HEART_POTIONS = [
    # ElementallisFillerItemData(
    #     name="Small Extra Heart Potion",
    #     type=ElementallisItemTypes.consumable,
    #     value=94,
    #     classification=ItemClassification.filler,
    #     weight=1,
    # ),
    # ElementallisFillerItemData(
    #     name="Medium Extra Heart Potion",
    #     type=ElementallisItemTypes.consumable,
    #     value=130,
    #     classification=ItemClassification.filler,
    #     weight=1,
    # ),
]
"List of all extra heart potions"


HEALTH_POTIONS = [
    ElementallisFillerItemData(
        name="Small Health Potion",
        type=ElementallisItemTypes.consumable,
        value=14,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="Medium Health Potion",
        type=ElementallisItemTypes.consumable,
        value=90,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="Large Health Potion",
        type=ElementallisItemTypes.consumable,
        value=91,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="Revive Potion",
        type=ElementallisItemTypes.consumable,
        value=99,
        classification=ItemClassification.filler,
        weight=1,
    ),
]
"List of all health potions"


MANA_POTIONS = [
    ElementallisFillerItemData(
        name="Small Mana Potion",
        type=ElementallisItemTypes.consumable,
        value=31,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="Medium Mana Potion",
        type=ElementallisItemTypes.consumable,
        value=92,
        classification=ItemClassification.filler,
        weight=1,
    ),
    ElementallisFillerItemData(
        name="Large Mana Potion",
        type=ElementallisItemTypes.consumable,
        value=93,
        classification=ItemClassification.filler,
        weight=1,
    ),
]
"List of all mana potions"
