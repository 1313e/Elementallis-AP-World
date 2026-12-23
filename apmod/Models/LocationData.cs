using ElementallisAP.Enums;

namespace ElementallisAP.Models;

/// <summary>
/// Model holding data regarding a single AP location.
/// </summary>
/// <param name="LocationType">The type of the location.</param>
/// <param name="Index">Optionally the index of this location in the scene it appears in.</param>
public readonly record struct LocationData(LocationTypesEnum LocationType, int Index = 0);
