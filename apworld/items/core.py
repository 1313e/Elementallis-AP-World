# %% IMPORTS
import functools
import itertools
from collections import defaultdict
from collections.abc import Callable
from dataclasses import dataclass, field
from typing import Literal

from BaseClasses import CollectionState, ItemClassification, Item
from Options import PerGameCommonOptions

from ..constants import GAME_NAME
from ..enums import ElementallisItemTypes
from ..helpers import to_title


# All declaration
__all__ = [
    "FILLER_ITEMS",
    "ITEMS_DATA",
    "ITEMS_DATA_BY_ID",
    "ITEMS_DATA_BY_NAME",
    "ITEM_GROUPS",
    "PROGRESSION_ITEMS",
    "TRAP_ITEMS",
    "USEFUL_ITEMS",
    "ElementallisFillerItemData",
    "ElementallisItem",
    "ElementallisItemData",
    "ElementallisProgressionItemData",
    "ElementallisUsefulItemData",
    "ItemRequirements",
    "ItemRequirementsUnion",
]


# %% GLOBALS
ITEMS_DATA: list["ElementallisItemData"] = []
"List of all defined items"
ITEMS_DATA_BY_ID: dict[int, "ElementallisItemData"] = {}
"Dict of all defined items, separated by AP ID"
ITEMS_DATA_BY_NAME: dict[str, "ElementallisItemData"] = {}
"Dict of all defined items, separated by name"
ITEM_GROUPS: defaultdict[str, list[str]] = defaultdict(list)
"Dict of all defined item names per item group. Used by the ElementallisWorld"
PROGRESSION_ITEMS: list["ElementallisProgressionItemData"] = []
"List of all defined progression items"
USEFUL_ITEMS: list["ElementallisUsefulItemData"] = []
"List of all defined useful items"
FILLER_ITEMS: list["ElementallisFillerItemData"] = []
"List of all defined filler items"
TRAP_ITEMS: list["ElementallisFillerItemData"] = []
"List of all defined trap items"


# %% ITEM CLASS DEFINITION
class ElementallisItem(Item):
    game: str = GAME_NAME


# %% ITEM_REQUIREMENTS CLASS DEFINITION
class ItemRequirements:
    """
    Class used for specifying the item requirements of a region or location.

    """

    def __init__(
            self,
            *requirements: "ItemRequirements",
            progressive: dict["ElementallisProgressiveItemData", int] | None = None,
            progression: set["ElementallisProgressionItemData"] | None = None,
    ):
        """
        Initializes this item requirements, combining the given base `requirements` with the provided `progressive` and
        `progression` requirements.

        Args:
             requirements: Base requirements to use for this requirement.
             progressive: Dict of progressive items and their corresponding required count.
             progression: Set of required progression items.

        """

        # Set progressive and progression to empty containers if their defaults are used
        progressive = progressive or {}
        progression = progression or set()

        # Check that each item in progressive and progression are marked as progression items
        for item in [*progressive.keys(), *progression]:
            if item.classification != ItemClassification.progression:
                raise ValueError(f"Required item with name {item.name!r} is not a progression item")

        # Combine the base item requirements together with the additional requirements and store them
        self._progressive = functools.reduce(self._merge_dicts, (x.progressive for x in requirements), progressive)
        self._progression = {*itertools.chain.from_iterable(x.progression for x in requirements), *progression}

    def __or__(self, other: "ItemRequirements | ItemRequirementsUnion") -> "ItemRequirementsUnion":
        return ItemRequirementsUnion(or_requirements=[self, other])

    def __and__(self, other: "ItemRequirements | ItemRequirementsUnion") -> "ItemRequirementsUnion":
        return ItemRequirementsUnion(and_requirements=[self, other])

    @property
    def progressive(self) -> dict["ElementallisProgressiveItemData", int]:
        """
        Dict of progressive items and their corresponding required count.

        """

        return self._progressive

    @property
    def progression(self) -> set["ElementallisProgressionItemData"]:
        """
        Set of required progression items.

        """

        return self._progression

    @staticmethod
    def _merge_dicts(dct1: dict, dct2: dict) -> dict:
        return {k: max(dct1.get(k, 0), dct2.get(k, 0)) for k in {*dct1.keys(), *dct2.keys()}}

    def create_access_rule(self, player: int, options: PerGameCommonOptions) -> Callable[[CollectionState], bool]:
        """
        Creates the access rule function for this instance and returns it.

        This function can be used as the access rule when creating :class:`Region` and :class:`Location` instances.

        """

        # Determine all the requirements that must be satisfied
        requirements: dict[str, int] = {}

        # Add all the progressive requirements
        for item, count in self._progressive.items():
            # If this progressive item is always required or is toggled on in the options, add it
            if item.option_toggle_name is None or getattr(options, item.option_toggle_name):
                requirements[item.name] = count

        # Add all the progression requirements
        for item in self._progression:
            # If this progression item is always required or its progressive parent is NOT in use, add it
            if item.progressive_parent is None or not (
                    item.progressive_parent.option_toggle_name is None
                    or getattr(options, item.progressive_parent.option_toggle_name)
            ):
                requirements[item.name] = 1

            # Else, we have to add its progressive parent count equivalent to the requirements
            else:
                requirements = self._merge_dicts(
                    requirements,
                    {item.progressive_parent.name: item.progressive_parent.game_ids.index(item.game_id)+1},
                )

        # Create rule function that uses the CollectionState to determine if region/location is reachable
        def rule(state: CollectionState) -> bool:
            return all((state.has(name, player, count) for name, count in requirements.items()))

        # Return created rule
        return rule


class ItemRequirementsUnion:
    """
    Class used for specifying item requirement unions.

    """

    def __init__(
        self,
        or_requirements: list["ItemRequirements | ItemRequirementsUnion"] | None = None,
        and_requirements: list["ItemRequirements | ItemRequirementsUnion"] | None = None,
    ):
        """
        Initializes this item requirements union, combining the given `or_requirements` or `and_requirements` into a
        single union.

        """

        # Check that not both requirement types are provided
        if or_requirements is not None and and_requirements is not None:
            raise ValueError("Only one of 'or_requirements' and 'and_requirements' may be given.")

        # Store the given requirements
        _or_requirements = [*or_requirements] if or_requirements is not None else []
        _and_requirements = [*and_requirements] if and_requirements is not None else []
        self._or_requirements: list["ItemRequirements | ItemRequirementsUnion"] = _or_requirements
        self._and_requirements: list["ItemRequirements | ItemRequirementsUnion"] = _and_requirements

    def __or__(self, other: "ItemRequirements | ItemRequirementsUnion") -> "ItemRequirementsUnion":
        return ItemRequirementsUnion(or_requirements=[self, other])

    def __and__(self, other: "ItemRequirements | ItemRequirementsUnion") -> "ItemRequirementsUnion":
        return ItemRequirementsUnion(and_requirements=[self, other])

    def create_access_rule(self, player: int, options: PerGameCommonOptions) -> Callable[[CollectionState], bool]:
        """
        Creates the access rule function for this instance and returns it.

        This function can be used as the access rule when creating :class:`Region` and :class:`Location` instances.

        """

        # Create rule function that uses the CollectionState to determine if region/location is reachable
        if self._or_requirements:
            rules = [x.create_access_rule(player, options) for x in self._or_requirements]

            def rule(state: CollectionState) -> bool:
                return any((x(state) for x in rules))
        else:
            rules = [x.create_access_rule(player, options) for x in self._and_requirements]

            def rule(state: CollectionState) -> bool:
                return all((x(state) for x in rules))

        # Return created rule
        return rule


# %% ITEM_DATA CLASS DEFINITIONS
@dataclass
class ElementallisItemData:
    """
    Dataclass used for specifying an item.

    """

    name: str
    "Name of this item"
    type: ElementallisItemTypes
    "Type of this item"
    classification: ItemClassification
    "Classification of this item"
    count: int | None
    "Number of times this item exists. If None, this item has no defined count"
    value: int | None = None
    """
    Item type dependent value for this item. For example, for coins, this is the amount. For elements, this is the 
    element index. For items, this is the item ID. If *None*, there is no value associated with this item.
    """
    prefix: str | None = None
    "Prefix to use for this item's name. By default, the item type is used"
    ap_id: int = field(init=False)
    "ID of this item within AP"

    def __eq__(self, other: "ElementallisItemData") -> bool:
        return self.ap_id == other.ap_id

    def __hash__(self) -> int:
        return self.ap_id

    def __post_init__(self):
        # Add the item type as a prefix to the item name
        self.name = f"{self.prefix or to_title(self.type.name)} - {self.name}"

        # Set AP ID for this item
        self.ap_id = self.type*1000+(self.value if self.value is not None else 0)

        # Add self to the dicts
        ITEMS_DATA.append(self)
        ITEMS_DATA_BY_ID[self.ap_id] = self
        ITEMS_DATA_BY_NAME[self.name] = self
        ITEM_GROUPS[self.type.name].append(self.name)


@dataclass(eq=False)
class ElementallisProgressionItemData(ElementallisItemData):
    """
    Dataclass used for specifying a progression item.

    """

    classification: Literal[ItemClassification.progression] = field(default=ItemClassification.progression, init=False)
    count: int = 1

    def __post_init__(self):
        # Call super method
        super().__post_init__()

        # Add self to dict
        PROGRESSION_ITEMS.append(self)


@dataclass(eq=False)
class ElementallisUsefulItemData(ElementallisItemData):
    """
    Dataclass used for specifying a useful item.

    """

    classification: Literal[ItemClassification.useful] = field(default=ItemClassification.useful, init=False)
    count: int = 1

    def __post_init__(self):
        # Call super method
        super().__post_init__()

        # Add self to dict
        USEFUL_ITEMS.append(self)


@dataclass(eq=False)
class ElementallisFillerItemData(ElementallisItemData):
    """
    Dataclass used for specifying a filler item.

    """

    classification: Literal[ItemClassification.filler, ItemClassification.trap]
    count: None = field(default=None, init=False)
    weight: int = 1
    "Default weight of this filler item"

    def __post_init__(self):
        # Call super method
        super().__post_init__()

        # Add self to proper filler item dict
        if self.classification == ItemClassification.filler:
            FILLER_ITEMS.append(self)
        else:
            TRAP_ITEMS.append(self)
