using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Face Set", menuName = "Emoji Shooter/Face Set")]
public class FaceSet : ScriptableObject
{
    [SerializeField] private List<FaceStage> _stages = new List<FaceStage>();

    public IReadOnlyList<FaceStage> Stages => _stages;

    public int FindStageIndex(float healthRatio)
    {
        for (int stageIndex = 0; stageIndex < _stages.Count; stageIndex++)
        {
            if (healthRatio >= _stages[stageIndex].MinHealthRatio)
            {
                return stageIndex;
            }
        }

        return _stages.Count - 1;
    }
}
