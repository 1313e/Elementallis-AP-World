# %% IMPORTS
from .core import ElementallisUsefulItemData
from ..enums import ElementallisItemTypes

# All declaration
__all__ = [
    "GEMS",
    "FIRE_GEM",
    "NATURE_GEM",
    "ICE_GEM",
    "WATER_GEM",
    "EARTH_GEM",
    "WIND_GEM",
    "ELECTRICITY_GEM",
]


# %% ITEM DECLARATIONS
FIRE_GEM = ElementallisUsefulItemData(
    name="Fire Gem",
    type=ElementallisItemTypes.gem,
    value=110,
)

NATURE_GEM = ElementallisUsefulItemData(
    name="Nature Gem",
    type=ElementallisItemTypes.gem,
    value=111,
)

ICE_GEM = ElementallisUsefulItemData(
    name="Ice Gem",
    type=ElementallisItemTypes.gem,
    value=112,
)

WATER_GEM = ElementallisUsefulItemData(
    name="Water Gem",
    type=ElementallisItemTypes.gem,
    value=116,
)

EARTH_GEM = ElementallisUsefulItemData(
    name="Earth Gem",
    type=ElementallisItemTypes.gem,
    value=113,
)

WIND_GEM = ElementallisUsefulItemData(
    name="Wind Gem",
    type=ElementallisItemTypes.gem,
    value=114,
)

ELECTRICITY_GEM = ElementallisUsefulItemData(
    name="Electricity Gem",
    type=ElementallisItemTypes.gem,
    value=115,
)


GEMS = [
    FIRE_GEM,
    NATURE_GEM,
    ICE_GEM,
    WATER_GEM,
    EARTH_GEM,
    WIND_GEM,
    ELECTRICITY_GEM,
]
"List of all gem items"
