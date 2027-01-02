using ElementallisAP.Enums;
using ElementallisAP.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal class BeachAreaEdit : SceneEditBase
{
    public override ScenesEnum SceneName => ScenesEnum.BeachArea;
    public override LocationData[] APLocations => [];
    public override LocationReplacementData[] APLocationReplacements => [];
    public override void Apply(Scene scene)
    {
        // Destroy the ice block in the North of Cales Coast
        DestroyObject(scene, "SlidingColumn", new Vector2(212.5f, -88.0f));
    }
}
