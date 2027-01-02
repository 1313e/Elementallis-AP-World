using ElementallisAP.Enums;
using ElementallisAP.Models;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal class DesertAreaEdit : SceneEditBase
{
    public override ScenesEnum SceneName => ScenesEnum.DesertArea;
    public override LocationData[] APLocations => [
        // new(LocationTypesEnum.Chest, 9),  // INT_Chest (9)
    ];
    public override LocationReplacementData[] APLocationReplacements => [];
    public override void Apply(Scene scene){}
}
