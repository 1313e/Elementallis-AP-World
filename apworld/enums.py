# %% IMPORTS
from enum import IntEnum, StrEnum, auto

# All declaration
__all__ = [
    "ElementallisElements",
    "ElementallisItemTypes",
    "ElementallisLocationTypes",
    "ElementallisOptionGroups",
    "ElementallisScenes",
]


# %% ENUM DEFINITIONS
class ElementallisElements(IntEnum):
    """
    Enum defining the indexes of all elements in Elementallis.

    """

    fire = 0
    nature = 4
    ice = 5
    water = 1
    earth = 6
    wind = 3
    lightning = 2
    ether = 7


class ElementallisItemTypes(IntEnum):
    """
    Enum defining all item types in Elementallis.

    """

    armor = 1
    boss_container = auto()
    coins = auto()
    consumable = auto()
    element = auto()
    gem = auto()
    item = auto()
    journal = auto()
    heart_container = auto()
    heart_piece = auto()
    mana_shard = auto()
    ore = auto()
    shield = auto()
    story = auto()
    sword = auto()
    tablet_fragment = auto()
    temple_scroll = auto()


class ElementallisLocationTypes(IntEnum):
    """
    Enum defining all location types in Elementallis.

    """

    chest = 1
    heart_container = auto()
    loot = auto()
    red_mineral = auto()
    replacement = auto()
    wisp = auto()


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
    EarthTemple = auto()
    FireTemple = auto()
    ForestArea = auto()
    ForestCaves = auto()
    IceTemple = auto()
    LightningTemple = auto()
    NatureTemple = auto()
    WaterTemple = auto()
    WindArea = auto()
    WindTemple = auto()
