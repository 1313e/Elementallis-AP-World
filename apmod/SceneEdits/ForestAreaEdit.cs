using ElementallisAP.Enums;
using ElementallisAP.Models;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal class ForestAreaEdit : SceneEditBase
{
    public override ScenesEnum SceneName => ScenesEnum.ForestArea;
    public override LocationData[] APLocations => [
        new(LocationTypesEnum.Chest, 2),  // INT_Chest (1)
        // new(LocationTypesEnum.Chest, 9),  // INT_Chest 0!!!!
    ];
    public override void Apply(Scene scene){}
}
