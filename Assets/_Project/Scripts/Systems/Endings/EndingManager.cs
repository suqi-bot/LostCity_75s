using System.Collections.Generic;
using UnityEngine;
using Last90.Data;

namespace Last90.Systems.Endings
{
    public class EndingManager : MonoBehaviour
    {
        public static EndingManager Instance { get; private set; }

        [SerializeField] private EndingData[] _allEndings;

        public event System.Action<EndingData> OnEndingTriggered;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void CheckEndings(int currentDay)
        {
            foreach (var ending in _allEndings)
            {
                if (CheckConditions(ending, currentDay))
                {
                    TriggerEnding(ending);
                    return;
                }
            }
        }

        private bool CheckConditions(EndingData ending, int currentDay)
        {
            foreach (var condition in ending.conditions)
            {
                switch (condition.type)
                {
                    case EndingConditionType.DaysSurvived:
                        if (currentDay < condition.value) return false;
                        break;
                    case EndingConditionType.AllCharactersAlive:
                        if (!CharacterSystem.Instance.GetAliveCharacters().Count.Equals(
                            CharacterSystem.Instance.GetAllCharacters().Count)) return false;
                        break;
                    case EndingConditionType.CharacterDead:
                        var character = CharacterSystem.Instance.GetCharacter(
                            (CharacterID)System.Enum.Parse(typeof(CharacterID), condition.targetId));
                        if (character != null && character.IsAlive) return false;
                        break;
                }
            }
            return true;
        }

        public void TriggerEnding(EndingData ending)
        {
            OnEndingTriggered?.Invoke(ending);
            Core.GameManager.Instance.ChangeState(GameState.Ending);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}