using ElementallisAP.Enums;
using ElementallisAP.Models;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal class WindAreaEdit : SceneEditBase
{
    public override ScenesEnum SceneName => ScenesEnum.WindArea;
    public override LocationData[] APLocations => [
        new(LocationTypesEnum.Loot, 2),  // PU_Heart Piece (1)
    ];
    public override LocationReplacementData[] APLocationReplacements => [];
    public override void Apply(Scene scene){}
}
