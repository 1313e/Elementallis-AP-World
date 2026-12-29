# %% IMPORTS
from .core import ElementallisUsefulItemData
from ..enums import ElementallisItemTypes


# All declaration
__all__ = [
    "OVERWORLD_MAPS",
    "TEMPLE_MAPS",
]


# %% ITEM DECLARATIONS
OVERWORLD_MAPS = [
    ElementallisUsefulItemData(
        name="Rogentia Map",
        type=ElementallisItemTypes.item,
        value=8000,
    ),
    ElementallisUsefulItemData(
        name="Fageda Map",
        type=ElementallisItemTypes.item,
        value=8001,
    ),
    ElementallisUsefulItemData(
        name="Draganeu Map",
        type=ElementallisItemTypes.item,
        value=8002,
    ),
    ElementallisUsefulItemData(
        name="Cales Map",
        type=ElementallisItemTypes.item,
        value=8003,
    ),
    ElementallisUsefulItemData(
        name="Essedegat Map",
        type=ElementallisItemTypes.item,
        value=8004,
    ),
    ElementallisUsefulItemData(
        name="Tramunt Map",
        type=ElementallisItemTypes.item,
        value=8005,
    ),
    ElementallisUsefulItemData(
        name="Vil-laraig Map",
        type=ElementallisItemTypes.item,
        value=8006,
    ),
    ElementallisUsefulItemData(
        name="Academy Map",
        type=ElementallisItemTypes.item,
        value=8007,
    ),
]
"List of all overworld maps"


TEMPLE_MAPS = [
    ElementallisUsefulItemData(
        name="Fire Temple Map",
        type=ElementallisItemTypes.item,
        value=32,
    ),
    ElementallisUsefulItemData(
        name="Nature Temple Map",
        type=ElementallisItemTypes.item,
        value=9000,
    ),
    ElementallisUsefulItemData(
        name="Ice Temple Map",
        type=ElementallisItemTypes.item,
        value=55,
    ),
    ElementallisUsefulItemData(
        name="Water Temple Map",
        type=ElementallisItemTypes.item,
        value=58,
    ),
    ElementallisUsefulItemData(
        name="Earth Temple Map",
        type=ElementallisItemTypes.item,
        value=60,
    ),
    ElementallisUsefulItemData(
        name="Wind Temple Map",
        type=ElementallisItemTypes.item,
        value=64,
    ),
    ElementallisUsefulItemData(
        name="Electricity Temple Map",
        type=ElementallisItemTypes.item,
        value=133,
    ),
    ElementallisUsefulItemData(
        name="Aether Temple Map",
        type=ElementallisItemTypes.item,
        value=163,
    ),
]
"List of all temple maps"
