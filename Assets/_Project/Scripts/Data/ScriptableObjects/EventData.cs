using UnityEngine;
using Last90.Data;

namespace Last90.Data
{
    [CreateAssetMenu(fileName = "NewEvent", menuName = "Last90/Event Data")]
    public class EventData : ScriptableObject
    {
        public string eventId;
        public string title;
        [TextArea(3, 6)] public string description;
        public EventCategory category;
        public float weight = 1f;
        public int minDay = 1;
        public int maxDay = 999;
        public EventCondition[] conditions;
        public EventChoice[] choices;
        public string[] chainFollowUpIds;
    }

    [System.Serializable]
    public class EventCondition
    {
        public EventConditionType type;
        public string targetId;
        public float minValue;
        public float maxValue;
        public string requiredFlag;
    }

    [System.Serializable]
    public class EventChoice
    {
        public string text;
        [TextArea(1, 3)] public string preview;
        public EventEffect[] effects;
        public string[] setFlags;
        public string[] removeFlags;
        public string requiredTrait;
        public string forbiddenTrait;
    }

    [System.Serializable]
    public class EventEffect
    {
        public EventEffectType type;
        public string targetId;
        public float value;
    }

    public enum EventConditionType
    {
        FlagCheck,
        DayRange,
        AttributeCheck,
        ItemCheck,
        TraitCheck,
        CharacterAlive
    }

    public enum EventEffectType
    {
        AttributeChange,
        ItemAdd,
        ItemRemove,
        SetFlag,
        UnlockLocation,
        TriggerEvent
    }
}