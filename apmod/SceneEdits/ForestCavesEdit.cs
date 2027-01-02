using ElementallisAP.Enums;
using ElementallisAP.Models;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal class ForestCavesEdit : SceneEditBase
{
    public override ScenesEnum SceneName => ScenesEnum.ForestCaves;
    public override LocationData[] APLocations => [
        new(LocationTypesEnum.Loot, 0),  // PU_Journal 15
    ];
    public override LocationReplacementData[] APLocationReplacements => [];
    public override void Apply(Scene scene){}
}
