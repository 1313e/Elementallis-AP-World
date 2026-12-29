# %% IMPORTS
from dataclasses import dataclass

from . import items, requirements

# All declaration
__all__ = [
    "ElementallisRegionData",
    "REGIONS_DATA",
    "FAGEDA_FOREST_OUTER",
]


# %% GLOBALS
REGIONS_DATA: list["ElementallisRegionData"] = []
"List of all defined regions"


# %% REGION_DATA CLASS DEFINITION
@dataclass
class ElementallisRegionData:
    """
    Dataclass used for specifying a region within Elementallis.

    """

    name: str
    "Name of this region"
    parents: dict["ElementallisRegionData", items.ItemRequirements] | None = None
    """
    The parents of this region with their associated connection requirements. If None, this region is reachable from the
    origin region with no requirements.
    """

    def __post_init__(self):
        # Add self to the REGIONS_DATA list
        REGIONS_DATA.append(self)


# %% REGION DECLARATIONS
FAGEDA_FOREST_OUTER = ElementallisRegionData(
    name="Fageda Forest (Outer)",
)
