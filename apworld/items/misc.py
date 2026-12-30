# %% IMPORTS
from .core import ElementallisProgressionItemData, ElementallisUsefulItemData
from ..enums import ElementallisItemTypes

# All declaration
__all__ = [
    "BESTIARY",
    "ELEMENTADIUM_ORE",
    "HEART_CONTAINER",
    "HEART_PIECE",
    "MANA_SHARD",
    "MARKERS",
    "SEWING_KIT",
]


# %% ITEM DECLARATIONS
BESTIARY = ElementallisProgressionItemData(
    name="Bestiary",
    type=ElementallisItemTypes.item,
    value=129,
)


ELEMENTADIUM_ORE = ElementallisProgressionItemData(
    name="Elementadium Ore",
    type=ElementallisItemTypes.ore,
    value=13,
    count=10,
)


HEART_CONTAINER = ElementallisUsefulItemData(
    name="Heart Container",
    type=ElementallisItemTypes.heart_container,
    count=8,
)


HEART_PIECE = ElementallisUsefulItemData(
    name="Heart Piece",
    type=ElementallisItemTypes.heart_piece,
    count=36,
)


MANA_SHARD = ElementallisUsefulItemData(
    name="Mana Shard",
    type=ElementallisItemTypes.mana_shard,
    count=32,
)


MARKERS = [
    ElementallisUsefulItemData(
        name="Markers (Chest)",
        type=ElementallisItemTypes.item,
        value=156,
    ),
    ElementallisUsefulItemData(
        name="Markers (Exclamation)",
        type=ElementallisItemTypes.item,
        value=158,
    ),
    ElementallisUsefulItemData(
        name="Markers (Potion)",
        type=ElementallisItemTypes.item,
        value=159,
    ),
    ElementallisUsefulItemData(
        name="Markers (Skull)",
        type=ElementallisItemTypes.item,
        value=157,
    ),
]
"List of all markers items"


SEWING_KIT = ElementallisUsefulItemData(
    name="Sewing Kit",
    type=ElementallisItemTypes.item,
    value=47,
    count=6,
)


