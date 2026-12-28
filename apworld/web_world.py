# %% IMPORTS
from collections import defaultdict
from dataclasses import fields

from .options import ElementallisOption, ElementallisOptions

from Options import OptionGroup
from worlds.AutoWorld import WebWorld

# All declaration
__all__ = ["ElementallisWebWorld"]


# %% GLOBALS
OPTION_GROUPS = defaultdict(list)
for option_cls in [x.type for x in fields(ElementallisOptions)
                   if not isinstance(x.type, str) and issubclass(x.type, ElementallisOption)]:
    OPTION_GROUPS[option_cls.elementallis_option_group].append(option_cls)


# %% WEB_WORLD CLASS DEFINITION
class ElementallisWebWorld(WebWorld):
    """
    Web world for Elementallis.

    """

    option_groups = [OptionGroup(name=name, options=options) for name, options in OPTION_GROUPS.items()]
