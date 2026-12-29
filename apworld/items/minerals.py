# %% IMPORTS
from .core import ElementallisProgressionItemData
from ..enums import ElementallisItemTypes

# All declaration
__all__ = [
    "MINERALS",
    "AGATE",
    "FLUORITE",
    "IRON",
    "MALACHITE",
    "RUBY",
    "SAPPHIRE",
    "TOPAZ",
]


# %% ITEM DECLARATIONS
AGATE = ElementallisProgressionItemData(
    name="Agate",
    type=ElementallisItemTypes.story,
    value=34,
)

FLUORITE = ElementallisProgressionItemData(
    name="Fluorite",
    type=ElementallisItemTypes.story,
    value=35,
)

IRON = ElementallisProgressionItemData(
    name="Iron",
    type=ElementallisItemTypes.story,
    value=36,
)

MALACHITE = ElementallisProgressionItemData(
    name="Malachite",
    type=ElementallisItemTypes.story,
    value=37,
)

RUBY = ElementallisProgressionItemData(
    name="Ruby",
    type=ElementallisItemTypes.story,
    value=38,
)

SAPPHIRE = ElementallisProgressionItemData(
    name="Sapphire",
    type=ElementallisItemTypes.story,
    value=39,
)

TOPAZ = ElementallisProgressionItemData(
    name="Topaz",
    type=ElementallisItemTypes.story,
    value=40,
)


MINERALS = [
    AGATE,
    FLUORITE,
    IRON,
    MALACHITE,
    RUBY,
    SAPPHIRE,
    TOPAZ,
]
"List of all minerals"
