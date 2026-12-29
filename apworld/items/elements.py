# %% IMPORTS
from .core import ElementallisProgressionItemData
from ..enums import ElementallisItemTypes, ElementallisElements

# All declarations
__all__ = [
    "ELEMENTS",
    "FIRE_ELEMENT",
    "NATURE_ELEMENT",
    "ICE_ELEMENT",
    "WATER_ELEMENT",
    "EARTH_ELEMENT",
    "WIND_ELEMENT",
    "ELECTRICITY_ELEMENT",
    "AETHER_ELEMENT",
]


# %% ITEM DECLARATIONS
FIRE_ELEMENT = ElementallisProgressionItemData(
    name="Fire Element",
    type=ElementallisItemTypes.element,
    value=ElementallisElements.fire,
)


NATURE_ELEMENT = ElementallisProgressionItemData(
    name="Nature Element",
    type=ElementallisItemTypes.element,
    value=ElementallisElements.nature,
)


ICE_ELEMENT = ElementallisProgressionItemData(
    name="Ice Element",
    type=ElementallisItemTypes.element,
    value=ElementallisElements.ice,
)


WATER_ELEMENT = ElementallisProgressionItemData(
    name="Water Element",
    type=ElementallisItemTypes.element,
    value=ElementallisElements.water,
)


EARTH_ELEMENT = ElementallisProgressionItemData(
    name="Earth Element",
    type=ElementallisItemTypes.element,
    value=ElementallisElements.earth,
)


WIND_ELEMENT = ElementallisProgressionItemData(
    name="Wind Element",
    type=ElementallisItemTypes.element,
    value=ElementallisElements.wind,
)


ELECTRICITY_ELEMENT = ElementallisProgressionItemData(
    name="Electricity Element",
    type=ElementallisItemTypes.element,
    value=ElementallisElements.lightning,
)


AETHER_ELEMENT = ElementallisProgressionItemData(
    name="Aether Element",
    type=ElementallisItemTypes.element,
    value=ElementallisElements.ether,
)


ELEMENTS = [
    FIRE_ELEMENT,
    NATURE_ELEMENT,
    ICE_ELEMENT,
    WATER_ELEMENT,
    EARTH_ELEMENT,
    WIND_ELEMENT,
    ELECTRICITY_ELEMENT,
    AETHER_ELEMENT,
]
"List of all elements"
