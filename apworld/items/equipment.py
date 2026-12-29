# %% IMPORTS
from .core import ElementallisProgressionItemData
from ..enums import ElementallisItemTypes

# All declaration
__all__ = [
    "ARMOR",
    "SHIELD",
    "SWORD",
]


# %% ITEM DECLARATIONS
ARMOR = ElementallisProgressionItemData(
    name="Progressive Armor",
    type=ElementallisItemTypes.armor,
    count=2,
)
SHIELD = ElementallisProgressionItemData(
    name="Shield",
    type=ElementallisItemTypes.shield,
)
SWORD = ElementallisProgressionItemData(
    name="Progressive Sword",
    type=ElementallisItemTypes.sword,
    count=2,
)
