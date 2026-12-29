# %% IMPORTS
# Import core module first
from . import core
from .core import *

# Import all other modules after
from . import (
    boss_containers,
    elements,
    equipment,
    filler,
    gems,
    journal_pages,
    keys,
    maps,
    minerals,
    misc,
    story,
    tablet_fragments,
    temple_scrolls,
)
from .boss_containers import *
from .elements import *
from .equipment import *
from .filler import *
from .gems import *
from .journal_pages import *
from .keys import *
from .maps import *
from .minerals import *
from .misc import *
from .story import *
from .tablet_fragments import *
from .temple_scrolls import *

# All declaration
__all__ = []
__all__.extend(boss_containers.__all__)
__all__.extend(core.__all__)
__all__.extend(elements.__all__)
__all__.extend(equipment.__all__)
__all__.extend(filler.__all__)
__all__.extend(gems.__all__)
__all__.extend(journal_pages.__all__)
__all__.extend(keys.__all__)
__all__.extend(maps.__all__)
__all__.extend(minerals.__all__)
__all__.extend(misc.__all__)
__all__.extend(story.__all__)
__all__.extend(tablet_fragments.__all__)
__all__.extend(temple_scrolls.__all__)
