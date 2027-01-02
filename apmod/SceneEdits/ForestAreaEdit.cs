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
        new(LocationTypesEnum.RedMineral, 1),  // INT_Mineral_Ore
    ];
    public override LocationReplacementData[] APLocationReplacements => [];
    public override void Apply(Scene scene)
    {
        // Destroy the NPC blocking the way to the Nature Temple until Fire Temple is beaten
        DestroyObject(scene, "Elfo (1)");
        
        // Destroy the two pegs that prevent leaving the Nature Temple area until temple is beaten
        DestroyObject(scene, "Orchard_60");
        DestroyObject(scene, "Orchard_60 (1)");
    }
}
