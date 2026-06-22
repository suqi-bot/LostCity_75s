using UnityEngine;
using Last90.Core;
using Last90.Data;

namespace Last90.Systems.Collection
{
    public class CollectionManager : MonoBehaviour
    {
        public static CollectionManager Instance { get; private set; }

        [SerializeField] private float _collectionDuration = 90f;
        [SerializeField] private Transform[] _itemSpawnPoints;
        [SerializeField] private Transform[] _familySpawnPoints;
        [SerializeField] private Transform _shelterEntrance;

        private bool _isActive = false;

        public event System.Action OnCollectionStarted;
        public event System.Action OnCollectionEnded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnEnable()
        {
            EventBus.Subscribe(GameEvents.COLLECTION_START, OnCollectionStart);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe(GameEvents.COLLECTION_START, OnCollectionStart);
        }

        private void OnCollectionStart(object data)
        {
            StartCollection();
        }

        public void StartCollection()
        {
            _isActive = true;
            TimeManager.Instance.StartCollectionTimer();
            TimeManager.Instance.OnTimerEnded += OnTimerEnded;
            OnCollectionStarted?.Invoke();
            SpawnItems();
            SpawnFamily();
        }

        private void SpawnItems()
        {
            // Items will be spawned via ItemSpawner component
        }

        private void SpawnFamily()
        {
            // Family members will be spawned at their designated points
        }

        private void OnTimerEnded()
        {
            EndCollection();
        }

        public void EndCollection()
        {
            _isActive = false;
            TimeManager.Instance.StopTimer();
            TimeManager.Instance.OnTimerEnded -= OnTimerEnded;

            float timeRemaining = TimeManager.Instance.TimeRemaining;
            EventBus.Publish(GameEvents.COLLECTION_END, timeRemaining);
            OnCollectionEnded?.Invoke();

            GameManager.Instance.ChangeState(GameState.TransitionToShelter);
        }

        public bool IsPlayerNearShelter()
        {
            // Check if player is within shelter entrance range
            return false;
        }

        public Transform GetShelterEntrance() => _shelterEntrance;

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}