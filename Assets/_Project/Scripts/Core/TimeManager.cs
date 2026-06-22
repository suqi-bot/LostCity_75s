using UnityEngine;

namespace Last90.Core
{
    public class TimeManager : MonoBehaviour
    {
        public static TimeManager Instance { get; private set; }

        [SerializeField] private float _collectionPhaseDuration = 90f;
        [SerializeField] private float _phase1End = 30f;
        [SerializeField] private float _phase2End = 60f;

        public float TimeRemaining { get; private set; }
        public bool IsTimerRunning { get; private set; }
        public int CurrentPhase { get; private set; } // 0, 1, 2

        public event System.Action<int> OnPhaseChanged;
        public event System.Action OnTimerEnded;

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

        public void StartCollectionTimer()
        {
            TimeRemaining = _collectionPhaseDuration;
            CurrentPhase = 0;
            IsTimerRunning = true;
        }

        private void Update()
        {
            if (!IsTimerRunning) return;

            TimeRemaining -= Time.deltaTime;

            int newPhase = TimeRemaining > _phase2End ? 0 :
                           TimeRemaining > _phase1End ? 1 : 2;

            if (newPhase != CurrentPhase)
            {
                CurrentPhase = newPhase;
                OnPhaseChanged?.Invoke(CurrentPhase);
            }

            if (TimeRemaining <= 0)
            {
                TimeRemaining = 0;
                IsTimerRunning = false;
                OnTimerEnded?.Invoke();
            }
        }

        public void StopTimer()
        {
            IsTimerRunning = false;
        }

        public float GetSpeedMultiplier()
        {
            return CurrentPhase switch
            {
                0 => 1f,
                1 => 0.8f,
                2 => 0.5f,
                _ => 1f
            };
        }

        public float GetCollectionEfficiency()
        {
            return CurrentPhase switch
            {
                0 => 1f,
                1 => 0.8f,
                2 => 0.5f,
                _ => 1f
            };
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}