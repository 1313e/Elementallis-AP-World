# %% IMPORTS
from enum import IntEnum, StrEnum, auto

# All declaration
__all__ = [
    "ElementallisItemTypes",
    "ElementallisLocationTypes",
    "ElementallisOptionGroups",
    "ElementallisScenes",
]


# %% ENUM DEFINITIONS
class ElementallisItemTypes(IntEnum):
    """
    Enum defining all item types in Elementallis.

    """

    coins = 1


class ElementallisLocationTypes(IntEnum):
    """
    Enum defining all location types in Elementallis.

    """

    chest = 1


class ElementallisOptionGroups(StrEnum):
    """
    Enum defining the various option groups for Elementallis.

    """

    logic = "Logic"
    qol = "Quality of Life"
    sanities = "Sanities"
    filler = "Filler Items"
    death_link = "Death Link"


class ElementallisScenes(IntEnum):
    """
    Enum defining all Unity `Scene` names in Elementallis.

    """

    BeachArea = 1
    DesertArea = auto()
    ForestArea = auto()
    NatureTemple = auto()
