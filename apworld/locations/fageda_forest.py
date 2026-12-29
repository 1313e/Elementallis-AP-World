# %% IMPORTS
from .core import ElementallisLocationData
from .. import regions, requirements
from ..enums import ElementallisLocationTypes, ElementallisScenes

# All declaration
__all__ = []


# %% LOCATION DECLARATIONS
_ = ElementallisLocationData(
    name="Chest behind Flower",
    type=ElementallisLocationTypes.chest,
    region=regions.FAGEDA_FOREST_OUTER,
    scene=ElementallisScenes.ForestArea,
    index=2,
)
