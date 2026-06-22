using System;
using UnityEngine;
using Last90.Data;
using Last90.Core;

namespace Last90.Systems
{
    public class SurvivalManager : MonoBehaviour
    {
        public static SurvivalManager Instance { get; private set; }

        public int CurrentDay { get; private set; } = 1;
        public int DifficultyLevel { get; private set; } = 0;

        public event Action<int> OnDayStarted;
        public event Action<int> OnDayEnded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void StartDay()
        {
            UpdateDifficulty();
            CharacterSystem.Instance.ApplyDailyConsumption();
            OnDayStarted?.Invoke(CurrentDay);
            EventBus.Publish(GameEvents.DAY_START, CurrentDay);
        }

        public void EndDay()
        {
            OnDayEnded?.Invoke(CurrentDay);
            EventBus.Publish(GameEvents.DAY_END, CurrentDay);
            CurrentDay++;
        }

        private void UpdateDifficulty()
        {
            if (CurrentDay <= 7) DifficultyLevel = 0;
            else if (CurrentDay <= 14) DifficultyLevel = 1;
            else if (CurrentDay <= 21) DifficultyLevel = 2;
            else if (CurrentDay <= 30) DifficultyLevel = 3;
            else DifficultyLevel = 4;
        }

        public float GetNegativeEventRate()
        {
            return DifficultyLevel switch
            {
                0 => 0.2f,
                1 => 0.3f,
                2 => 0.4f,
                3 => 0.5f,
                4 => 0.6f,
                _ => 0.3f
            };
        }

        public float GetExplorationRisk()
        {
            return DifficultyLevel switch
            {
                0 => 0.15f,
                1 => 0.25f,
                2 => 0.4f,
                3 => 0.55f,
                4 => 0.7f,
                _ => 0.25f
            };
        }

        public float GetResourceConsumptionMultiplier()
        {
            return DifficultyLevel switch
            {
                0 => 1.0f,
                1 => 1.0f,
                2 => 1.1f,
                3 => 1.2f,
                4 => 1.3f,
                _ => 1.0f
            };
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}