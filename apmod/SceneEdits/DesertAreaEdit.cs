using UnityEngine.SceneManagement;

namespace ElementallisAP.SceneEdits;

internal class DesertAreaEdit : SceneEditBase
{
    public override string SceneName => "DesertArea";
    public override int[] APChestIndexes => [9];
    public override void Apply(Scene scene){}
}
