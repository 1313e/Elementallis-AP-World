# %% IMPORTS
from dataclasses import dataclass, field

from BaseClasses import Location

from .. import items, regions
from ..constants import GAME_NAME
from ..enums import ElementallisLocationTypes, ElementallisScenes

# All declaration
__all__ = [
    "LOCATIONS_DATA",
    "LOCATIONS_DATA_BY_ID",
    "LOCATIONS_DATA_BY_TYPE",
    "ElementallisLocation",
    "ElementallisLocationData",
]


# %% GLOBALS
LOCATIONS_DATA: list["ElementallisLocationData"] = []
"List of all defined locations"
LOCATIONS_DATA_BY_ID: dict[int, "ElementallisLocationData"] = {}
"Dict of all defined locations, separated by AP ID"
LOCATIONS_DATA_BY_TYPE: dict[ElementallisLocationTypes, "ElementallisLocationData"] = {}
"Dict of all defined locations, separated by type"


# %% LOCATION CLASS DEFINITION
class ElementallisLocation(Location):
    game: str = GAME_NAME


# %% LOCATION_DATA CLASS DEFINITION
@dataclass
class ElementallisLocationData:
    """
    Dataclass used for specifying a location.

    """

    name: str
    "Name of this location"
    type: ElementallisLocationTypes
    "Type of this location"
    region: regions.ElementallisRegionData
    "The region of this location"
    scene: ElementallisScenes
    "The scene in Elementallis where this location is located"
    index: int | None = None
    "Optionally the index of this location in the scene it appears in"
    requirements: items.ItemRequirements | items.ItemRequirementsUnion = field(default_factory=items.ItemRequirements)
    "Required items to access this location, in addition to the region's requirements"
    ap_id: int = field(init=False)
    "ID of this location within AP"

    def __post_init__(self):
        # Add the region name as a prefix to the location name
        self.name = f"{self.region.name} - {self.name}"

        # Set AP ID for this location
        self.ap_id = self.scene*10000+self.type*100+(self.index if self.index is not None else 0)

        # Add self to the dicts
        LOCATIONS_DATA.append(self)
        LOCATIONS_DATA_BY_ID[self.ap_id] = self
        LOCATIONS_DATA_BY_TYPE[self.type] = self
