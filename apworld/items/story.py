# %% IMPORTS
from .core import ElementallisProgressionItemData, ElementallisUsefulItemData
from ..enums import ElementallisItemTypes

# All declaration
__all__ = [
    "COAL",
    "COMPASS",
    "DOUBLE_PORTION_STEW",
    "HEAVY_BALL",
    "LAMP",
    "ROPES",
    "STEW_CAULDRON",
    "UNIQUE_KEY",
    "VIP_PASS",
    "WALLET_UPGRADE",
    "WATERING_CAN",
]


# %% ITEM DECLARATIONS
COAL = ElementallisProgressionItemData(
    name="Coal",
    type=ElementallisItemTypes.story,
    value=46,
)


COMPASS = ElementallisUsefulItemData(
    name="Compass",
    type=ElementallisItemTypes.story,
    value=168,
)


DOUBLE_PORTION_STEW = ElementallisProgressionItemData(
    name="Double Portion of Stew",
    type=ElementallisItemTypes.story,
    value=121,
)


HEAVY_BALL = ElementallisProgressionItemData(
    name="Heavy Ball",
    type=ElementallisItemTypes.story,
    value=125,
)


LAMP = ElementallisProgressionItemData(
    name="Lamp",
    type=ElementallisItemTypes.story,
    value=123,
)


ROPES = ElementallisProgressionItemData(
    name="Ropes",
    type=ElementallisItemTypes.story,
    value=41,
)


STEW_CAULDRON = ElementallisProgressionItemData(
    name="Cauldron of Stew",
    type=ElementallisItemTypes.story,
    value=120,
)


UNIQUE_KEY = ElementallisProgressionItemData(
    name="Key to the only door in the village with a lock",
    type=ElementallisItemTypes.story,
    value=124,
)


VIP_PASS = ElementallisProgressionItemData(
    name="VIP Pass",
    type=ElementallisItemTypes.story,
    value=160,
)


WALLET_UPGRADE = ElementallisProgressionItemData(
    name="Wallet",
    type=ElementallisItemTypes.story,
    value=151,
    count=9,
)


WATERING_CAN = ElementallisProgressionItemData(
    name="Water Can",
    type=ElementallisItemTypes.story,
    value=122,
)
