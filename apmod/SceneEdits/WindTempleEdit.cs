using ElementallisAP.Enums;
using ElementallisAP.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal class WindTempleEdit : SceneEditBase
{
    public override ScenesEnum SceneName => ScenesEnum.WindTemple;
    public override LocationData[] APLocations => [
        new(LocationTypesEnum.HeartContainer),
        new(LocationTypesEnum.Wisp),
    ];
    public override LocationReplacementData[] APLocationReplacements => [];
    public override void Apply(Scene scene){}
}
