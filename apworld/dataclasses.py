# %% IMPORTS
from dataclasses import dataclass, asdict
from typing import Any

# All declaration
__all__ = [
    "ElementallisSlotData",
]


# %% DATACLASS DEFINITIONS
@dataclass
class ElementallisSlotData:
    output_id: str
    "Unique ID that identifies the output generated for this slot"

    @staticmethod
    def _to_camel_case(snake_str: str) -> str:
        parts = snake_str.split("_")
        return parts[0] + "".join(word.capitalize() for word in parts[1:])

    @classmethod
    def _camel_dict_factory(cls, items: list[tuple[str, Any]]) -> dict[str, Any]:
        return {cls._to_camel_case(key): value for key, value in items}

    def to_dict(self) -> dict[str, Any]:
        """
        Converts this instance to a dict and returns it.

        """

        return asdict(self, dict_factory=self._camel_dict_factory)
