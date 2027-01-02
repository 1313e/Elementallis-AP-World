# %% IMPORTS
from .core import ElementallisProgressionItemData
from ..enums import ElementallisItemTypes

# All declaration
__all__ = [
    "BOSS_CONTAINERS",
    "FIRE_CONTAINER",
    "NATURE_CONTAINER",
    "ICE_CONTAINER",
    "WATER_CONTAINER",
    "EARTH_CONTAINER",
    "WIND_CONTAINER",
    "ELECTRICITY_CONTAINER",
]


# %% ITEM DECLARATIONS
FIRE_CONTAINER = ElementallisProgressionItemData(
    name="Fire Container",
    type=ElementallisItemTypes.boss_container,
    value=100,
)

NATURE_CONTAINER = ElementallisProgressionItemData(
    name="Nature Container",
    type=ElementallisItemTypes.boss_container,
    value=101,
)

ICE_CONTAINER = ElementallisProgressionItemData(
    name="Ice Container",
    type=ElementallisItemTypes.boss_container,
    value=102,
)

WATER_CONTAINER = ElementallisProgressionItemData(
    name="Water Container",
    type=ElementallisItemTypes.boss_container,
    value=103,
)

EARTH_CONTAINER = ElementallisProgressionItemData(
    name="Earth Container",
    type=ElementallisItemTypes.boss_container,
    value=104,
)

WIND_CONTAINER = ElementallisProgressionItemData(
    name="Wind Container",
    type=ElementallisItemTypes.boss_container,
    value=105,
)

ELECTRICITY_CONTAINER = ElementallisProgressionItemData(
    name="Electricity Container",
    type=ElementallisItemTypes.boss_container,
    value=106,
)


BOSS_CONTAINERS = [
    FIRE_CONTAINER,
    NATURE_CONTAINER,
    ICE_CONTAINER,
    WATER_CONTAINER,
    EARTH_CONTAINER,
    WIND_CONTAINER,
    ELECTRICITY_CONTAINER,
]
"List of all boss containers"
