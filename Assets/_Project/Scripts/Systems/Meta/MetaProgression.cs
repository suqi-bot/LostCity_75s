using UnityEngine;
using Last90.Data;

namespace Last90.Systems.Meta
{
    public class MetaProgression : MonoBehaviour
    {
        public static MetaProgression Instance { get; private set; }

        private int _memoryFragments = 0;
        private bool[] _unlockedBuffs = new bool[5];
        private bool[] _unlockedEndings = new bool[12];

        public int MemoryFragments => _memoryFragments;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadProgress();
        }

        public void AddFragments(int amount)
        {
            _memoryFragments += amount;
            CheckUnlocks();
            SaveProgress();
        }

        private void CheckUnlocks()
        {
            if (_memoryFragments >= 10 && !_unlockedBuffs[0])
            {
                _unlockedBuffs[0] = true; // Experienced: +5s collection time
            }
            if (_memoryFragments >= 25 && !_unlockedBuffs[1])
            {
                _unlockedBuffs[1] = true; // Well Supplied: +2 food +1 water
            }
            if (_memoryFragments >= 50 && !_unlockedBuffs[2])
            {
                _unlockedBuffs[2] = true; // Lucky: -10% negative events
            }
            if (_memoryFragments >= 100 && !_unlockedBuffs[3])
            {
                _unlockedBuffs[3] = true; // Foresight: preview next day event
            }
            if (_memoryFragments >= 200 && !_unlockedBuffs[4])
            {
                _unlockedBuffs[4] = true; // True ending unlock
            }
        }

        public bool HasBuff(int index) => _unlockedBuffs[index];

        public void UnlockEnding(EndingType type)
        {
            _unlockedEndings[(int)type] = true;
            SaveProgress();
        }

        public bool IsEndingUnlocked(EndingType type) => _unlockedEndings[(int)type];

        private void SaveProgress()
        {
            PlayerPrefs.SetInt("MemoryFragments", _memoryFragments);
            for (int i = 0; i < _unlockedBuffs.Length; i++)
                PlayerPrefs.SetInt($"Buff_{i}", _unlockedBuffs[i] ? 1 : 0);
            for (int i = 0; i < _unlockedEndings.Length; i++)
                PlayerPrefs.SetInt($"Ending_{i}", _unlockedEndings[i] ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void LoadProgress()
        {
            _memoryFragments = PlayerPrefs.GetInt("MemoryFragments", 0);
            for (int i = 0; i < _unlockedBuffs.Length; i++)
                _unlockedBuffs[i] = PlayerPrefs.GetInt($"Buff_{i}", 0) == 1;
            for (int i = 0; i < _unlockedEndings.Length; i++)
                _unlockedEndings[i] = PlayerPrefs.GetInt($"Ending_{i}", 0) == 1;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}