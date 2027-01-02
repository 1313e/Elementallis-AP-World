using ElementallisAP.Enums;
using ElementallisAP.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal class FireTempleEdit : SceneEditBase
{
    public override ScenesEnum SceneName => ScenesEnum.FireTemple;
    public override LocationData[] APLocations => [
        new(LocationTypesEnum.HeartContainer),
        new(LocationTypesEnum.Wisp),
    ];
    public override LocationReplacementData[] APLocationReplacements => [
        new("ObtainFireAbilityWithoutMinigame", new Vector2(4.5f, 146.16f), new Vector2(1.0187f, 2.1659f), new Vector2(0.0013f, -0.5634f), 0, "Room 19"),
    ];
    public override void Apply(Scene scene)
    {
        // Make sure the two entrance torches in the element room stay lit
        FindObject(scene, "TorchUnlit", new Vector2(3.5f, 125.5f)).GetComponent<Torch>().initialyLit = true;
        FindObject(scene, "TorchUnlit (1)", new Vector2(5.5f, 125.5f)).GetComponent<Torch>().initialyLit = true;
        Plugin.BepinLogger.LogInfo($"[{SceneName}] Modified entrance torches in element room (Room 19) to stay lit.");
    }
}
