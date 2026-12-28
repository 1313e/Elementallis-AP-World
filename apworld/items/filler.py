# %% IMPORTS
from BaseClasses import ItemClassification

from .core import ElementallisFillerItemData
from ..enums import ElementallisItemTypes

# All declaration
__all__ = []


# %% ITEM DECLARATIONS
_ = ElementallisFillerItemData(
    name="5",
    type=ElementallisItemTypes.coins,
    value=5,
    classification=ItemClassification.filler,
    weight=1,
)
_ = ElementallisFillerItemData(
    name="10",
    type=ElementallisItemTypes.coins,
    value=10,
    classification=ItemClassification.filler,
    weight=1,
)
_ = ElementallisFillerItemData(
    name="20",
    type=ElementallisItemTypes.coins,
    value=20,
    classification=ItemClassification.filler,
    weight=1,
)
_ = ElementallisFillerItemData(
    name="50",
    type=ElementallisItemTypes.coins,
    value=50,
    classification=ItemClassification.filler,
    weight=1,
)
_ = ElementallisFillerItemData(
    name="100",
    type=ElementallisItemTypes.coins,
    value=100,
    classification=ItemClassification.filler,
    weight=1,
)
