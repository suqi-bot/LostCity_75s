using UnityEngine;
using Last90.Data;

namespace Last90.Data
{
    [CreateAssetMenu(fileName = "NewEnding", menuName = "Last90/Ending Data")]
    public class EndingData : ScriptableObject
    {
        public EndingType type;
        public string endingName;
        [TextArea(3, 6)] public string description;
        public Sprite endingCG;
        public EndingCondition[] conditions;
        public int priority = 0;
        public int memoryFragmentsReward = 10;
    }

    [System.Serializable]
    public class EndingCondition
    {
        public EndingConditionType type;
        public string targetId;
        public float value;
    }

    public enum EndingConditionType
    {
        DaysSurvived,
        AllCharactersAlive,
        CharacterDead,
        ItemOwned,
        FlagSet,
        BranchActive,
        TotalOutings,
        TotalRadiation,
        TotalSanity,
        MultiRunCompletion
    }
}