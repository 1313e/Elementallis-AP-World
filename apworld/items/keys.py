# %% IMPORTS
from .core import ElementallisProgressionItemData
from ..enums import ElementallisItemTypes

# All declaration
__all__ = [
    "MASTER_KEYS",
    "SMALL_KEYS",
    "FIRE_TEMPLE_MASTER_KEY",
    "NATURE_TEMPLE_MASTER_KEY",
    "ICE_TEMPLE_MASTER_KEY",
    "WATER_TEMPLE_MASTER_KEY",
    "EARTH_TEMPLE_MASTER_KEY",
    "WIND_TEMPLE_MASTER_KEY",
    "ELECTRICITY_TEMPLE_MASTER_KEY",
    "AETHER_TEMPLE_MASTER_KEY",
    "FIRE_TEMPLE_SMALL_KEY",
    "NATURE_TEMPLE_SMALL_KEY",
    "ICE_TEMPLE_SMALL_KEY",
    "WATER_TEMPLE_SMALL_KEY",
    "EARTH_TEMPLE_SMALL_KEY",
    "WIND_TEMPLE_SMALL_KEY",
    "ELECTRICITY_TEMPLE_SMALL_KEY",
    "ACADEMY_SMALL_KEY",
    "AETHER_TEMPLE_SMALL_KEY",
]


# %% ITEM DECLARATIONS
FIRE_TEMPLE_MASTER_KEY = ElementallisProgressionItemData(
    name="Fire Temple Master Key",
    type=ElementallisItemTypes.item,
    value=33,
)


NATURE_TEMPLE_MASTER_KEY = ElementallisProgressionItemData(
    name="Nature Temple Master Key",
    type=ElementallisItemTypes.item,
    value=51,
)


ICE_TEMPLE_MASTER_KEY = ElementallisProgressionItemData(
    name="Ice Temple Master Key",
    type=ElementallisItemTypes.item,
    value=53,
)


WATER_TEMPLE_MASTER_KEY = ElementallisProgressionItemData(
    name="Wind Temple Master Key",
    type=ElementallisItemTypes.item,
    value=57,
)


EARTH_TEMPLE_MASTER_KEY = ElementallisProgressionItemData(
    name="Earth Temple Master Key",
    type=ElementallisItemTypes.item,
    value=62,
)


WIND_TEMPLE_MASTER_KEY = ElementallisProgressionItemData(
    name="Wind Temple Master Key",
    type=ElementallisItemTypes.item,
    value=63,
)


ELECTRICITY_TEMPLE_MASTER_KEY = ElementallisProgressionItemData(
    name="Electricity Temple Master Key",
    type=ElementallisItemTypes.item,
    value=132,
)


AETHER_TEMPLE_MASTER_KEY = ElementallisProgressionItemData(
    name="Aether Temple Master Key",
    type=ElementallisItemTypes.item,
    value=200,
)


MASTER_KEYS = [
    FIRE_TEMPLE_MASTER_KEY,
    NATURE_TEMPLE_MASTER_KEY,
    ICE_TEMPLE_MASTER_KEY,
    WATER_TEMPLE_MASTER_KEY,
    EARTH_TEMPLE_MASTER_KEY,
    WIND_TEMPLE_MASTER_KEY,
    ELECTRICITY_TEMPLE_MASTER_KEY,
    AETHER_TEMPLE_MASTER_KEY,
]
"List of all temple master keys"


FIRE_TEMPLE_SMALL_KEY = ElementallisProgressionItemData(
    name="Fire Temple Small Key",
    type=ElementallisItemTypes.item,
    value=43,
    count=3,
)


NATURE_TEMPLE_SMALL_KEY = ElementallisProgressionItemData(
    name="Nature Temple Small Key",
    type=ElementallisItemTypes.item,
    value=54,
    count=3,
)


ICE_TEMPLE_SMALL_KEY = ElementallisProgressionItemData(
    name="Ice Temple Small Key",
    type=ElementallisItemTypes.item,
    value=52,
    count=3,
)


WATER_TEMPLE_SMALL_KEY = ElementallisProgressionItemData(
    name="Water Temple Small Key",
    type=ElementallisItemTypes.item,
    value=56,
    count=4,
)


EARTH_TEMPLE_SMALL_KEY = ElementallisProgressionItemData(
    name="Earth Temple Small Key",
    type=ElementallisItemTypes.item,
    value=61,
    count=5,
)


WIND_TEMPLE_SMALL_KEY = ElementallisProgressionItemData(
    name="Wind Temple Small Key",
    type=ElementallisItemTypes.item,
    value=59,
    count=3,
)


ELECTRICITY_TEMPLE_SMALL_KEY = ElementallisProgressionItemData(
    name="Electricity Temple Small Key",
    type=ElementallisItemTypes.item,
    value=131,
    count=4,
)


ACADEMY_SMALL_KEY = ElementallisProgressionItemData(
    name="Academy Small Key",
    type=ElementallisItemTypes.item,
    value=161,
    count=2,
)


AETHER_TEMPLE_SMALL_KEY = ElementallisProgressionItemData(
    name="Aether Temple Small Key",
    type=ElementallisItemTypes.item,
    value=162,
    count=6,
)


SMALL_KEYS = [
    FIRE_TEMPLE_SMALL_KEY,
    NATURE_TEMPLE_SMALL_KEY,
    ICE_TEMPLE_SMALL_KEY,
    WATER_TEMPLE_SMALL_KEY,
    EARTH_TEMPLE_SMALL_KEY,
    WIND_TEMPLE_SMALL_KEY,
    ELECTRICITY_TEMPLE_SMALL_KEY,
    ACADEMY_SMALL_KEY,
    AETHER_TEMPLE_SMALL_KEY,
]
"List of all temple small keys"
