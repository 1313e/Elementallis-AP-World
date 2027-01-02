using ElementallisAP.Enums;
using ElementallisAP.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal class NatureTempleEdit : SceneEditBase
{
    public override ScenesEnum SceneName => ScenesEnum.NatureTemple;
    public override LocationData[] APLocations => [
        new(LocationTypesEnum.HeartContainer),
        new(LocationTypesEnum.Wisp),
    ];
    public override LocationReplacementData[] APLocationReplacements => [];
    public override void Apply(Scene scene)
    {
        // Destroy the block at the entrance of the Nature Temple
        DestroyObject(scene, "INT_ElevableBlock", new Vector2(4.5f, -4f));
    }
}
