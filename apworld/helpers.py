# %% IMPORTS
# All declaration
__all__ = [
    "to_title",
]


# %% HELPER FUNCTION DEFINITIONS
def to_title(text: str) -> str:
    """
    Converts the given `text` to a title, converting underscores to spaces and capitalizing the first letter in each
    word.

    """

    return " ".join((x.capitalize() for x in text.split("_")))
