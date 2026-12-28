# %% IMPORTS
from dataclasses import dataclass

from Options import PerGameCommonOptions, OptionCounter, Range, Toggle

from . import items
from .enums import ElementallisOptionGroups

# All declaration
__all__ = ["ElementallisOption", "ElementallisOptions"]


# %% HELPER CLASSES
class ElementallisOption:
    """
    Mixin class for Elementallis options.

    """

    elementallis_option_group: ElementallisOptionGroups
    "Group to which this option belongs"


# %% OPTION CLASSES
class FillerItemWeights(OptionCounter, ElementallisOption):
    """
    The weights of each filler item to be chosen when a filler item is required.

    """

    elementallis_option_group = ElementallisOptionGroups.filler
    display_name = "Filler Item Weights"
    min = 0
    cull_zeroes = True
    valid_keys = [x.name for x in items.FILLER_ITEMS]
    default = {x.name: x.weight for x in items.FILLER_ITEMS}


class EnableTraps(Toggle, ElementallisOption):
    """
    Add traps to the filler item pool.

    """

    elementallis_option_group = ElementallisOptionGroups.filler
    display_name = "Enable Traps"


class TrapFillerChance(Range, ElementallisOption):
    """
    The percent chance for a filler item to be a trap instead.

    Has no effect if traps are not enabled.

    """

    elementallis_option_group = ElementallisOptionGroups.filler
    display_name = "Trap Filler Chance"
    range_start = 0
    range_end = 100
    default = 5


class TrapItemWeights(OptionCounter, ElementallisOption):
    """
    The weights of each trap to be chosen when a trap item is required.

    Has no effect if traps are not enabled.

    """

    elementallis_option_group = ElementallisOptionGroups.filler
    display_name = "Trap Item Weights"
    min = 0
    cull_zeroes = True
    valid_keys = [x.name for x in items.TRAP_ITEMS]
    default = {x.name: x.weight for x in items.TRAP_ITEMS}


# %% ELEMENTALLIS OPTIONS CLASS
@dataclass
class ElementallisOptions(PerGameCommonOptions):
    filler_item_weights: FillerItemWeights
    enable_traps: EnableTraps
    trap_filler_chance: TrapFillerChance
    trap_item_weights: TrapItemWeights
