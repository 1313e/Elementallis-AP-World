using ElementallisAP.Enums;

namespace ElementallisAP.Models;

/// <summary>
/// Model holding data regarding a single AP item.
/// </summary>
/// <param name="ItemType">The type of the item.</param>
/// <param name="Value">Optionally a value associated with this item, like amount for coins or ability index for elements.</param>
public readonly record struct ItemData(ItemTypesEnum ItemType, int Value = 0);
