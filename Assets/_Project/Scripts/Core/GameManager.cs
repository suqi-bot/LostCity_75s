using UnityEngine;
using Last90.Data;

namespace Last90.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState CurrentState { get; private set; } = GameState.MainMenu;
        public int CurrentDay { get; private set; } = 1;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void ChangeState(GameState newState)
        {
            CurrentState = newState;
            EventBus.Publish("state_changed", newState);
        }

        public void StartNewGame()
        {
            CurrentDay = 1;
            ChangeState(GameState.CollectionPhase);
            EventBus.Publish(GameEvents.COLLECTION_START);
        }

        public void AdvanceDay()
        {
            CurrentDay++;
            ChangeState(GameState.ShelterDayStart);
            EventBus.Publish(GameEvents.DAY_START, CurrentDay);
        }

        public void EndGame()
        {
            ChangeState(GameState.GameOver);
            EventBus.Publish(GameEvents.GAME_OVER);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}