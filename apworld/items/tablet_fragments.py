# %% IMPORTS
from .core import ElementallisProgressionItemData
from ..enums import ElementallisItemTypes, ElementallisElements

# All declaration
__all__ = [
    "TABLET_FRAGMENTS",
    "FIRE_TABLET_FRAGMENT",
    "NATURE_TABLET_FRAGMENT",
    "ICE_TABLET_FRAGMENT",
    "WATER_TABLET_FRAGMENT",
    "EARTH_TABLET_FRAGMENT",
    "WIND_TABLET_FRAGMENT",
    "ELECTRICITY_TABLET_FRAGMENT",
]


# %% ITEM DECLARATIONS
FIRE_TABLET_FRAGMENT = ElementallisProgressionItemData(
    name="Fire Tablet Fragment",
    type=ElementallisItemTypes.tablet_fragment,
    value=ElementallisElements.fire,
    count=4,
)


NATURE_TABLET_FRAGMENT = ElementallisProgressionItemData(
    name="Nature Tablet Fragment",
    type=ElementallisItemTypes.tablet_fragment,
    value=ElementallisElements.nature,
    count=4,
)


ICE_TABLET_FRAGMENT = ElementallisProgressionItemData(
    name="Ice Tablet Fragment",
    type=ElementallisItemTypes.tablet_fragment,
    value=ElementallisElements.ice,
    count=4,
)


WATER_TABLET_FRAGMENT = ElementallisProgressionItemData(
    name="Water Tablet Fragment",
    type=ElementallisItemTypes.tablet_fragment,
    value=ElementallisElements.water,
    count=4,
)


EARTH_TABLET_FRAGMENT = ElementallisProgressionItemData(
    name="Earth Tablet Fragment",
    type=ElementallisItemTypes.tablet_fragment,
    value=ElementallisElements.earth,
    count=4,
)


WIND_TABLET_FRAGMENT = ElementallisProgressionItemData(
    name="Wind Tablet Fragment",
    type=ElementallisItemTypes.tablet_fragment,
    value=ElementallisElements.wind,
    count=4,
)


ELECTRICITY_TABLET_FRAGMENT = ElementallisProgressionItemData(
    name="Electricity Tablet Fragment",
    type=ElementallisItemTypes.tablet_fragment,
    value=ElementallisElements.lightning,
    count=4,
)


TABLET_FRAGMENTS = [
    FIRE_TABLET_FRAGMENT,
    NATURE_TABLET_FRAGMENT,
    ICE_TABLET_FRAGMENT,
    WATER_TABLET_FRAGMENT,
    EARTH_TABLET_FRAGMENT,
    WIND_TABLET_FRAGMENT,
    ELECTRICITY_TABLET_FRAGMENT,
]
"List of all tablet fragments"
