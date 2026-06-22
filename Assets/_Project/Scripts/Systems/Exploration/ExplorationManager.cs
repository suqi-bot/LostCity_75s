using System.Collections.Generic;
using UnityEngine;
using Last90.Data;
using Last90.Utility;

namespace Last90.Systems.Exploration
{
    public class ExplorationManager : MonoBehaviour
    {
        public static ExplorationManager Instance { get; private set; }

        [SerializeField] private LocationData[] _locations;
        private Dictionary<LocationID, bool> _unlockedLocations = new();

        public event System.Action<LocationData, List<ItemData>> OnExplorationComplete;
        public event System.Action<CharacterID> OnCharacterLost;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            foreach (var loc in _locations)
            {
                _unlockedLocations[loc.id] = loc.isUnlockedByDefault;
            }
        }

        public List<LocationData> GetAvailableLocations()
        {
            var available = new List<LocationData>();
            foreach (var loc in _locations)
            {
                if (_unlockedLocations.TryGetValue(loc.id, out bool unlocked) && unlocked)
                    available.Add(loc);
            }
            return available;
        }

        public void UnlockLocation(LocationID id)
        {
            _unlockedLocations[id] = true;
        }

        public void StartExploration(CharacterID characterId, LocationData location, bool hasGasMask, bool hasFlashlight)
        {
            var character = CharacterSystem.Instance.GetCharacter(characterId);
            if (character == null || !character.IsAlive) return;

            float danger = CalculateDanger(location, character, hasGasMask, hasFlashlight);
            float roll = Random.Range(0f, 1f);

            var loot = new List<ItemData>();

            if (roll < danger * 0.3f)
            {
                // Light injury
                character.ModifyAttribute(AttributeType.Health, -10);
            }
            else if (roll < danger * 0.5f)
            {
                // Heavy injury
                character.ModifyAttribute(AttributeType.Health, -25);
            }
            else if (roll < danger * 0.7f)
            {
                // Radiation
                float radAmount = hasGasMask ? 7.5f : 15f;
                character.ModifyAttribute(AttributeType.Radiation, radAmount);
            }
            else if (roll < danger * 0.85f)
            {
                // Missing - will return in 3 days
                OnCharacterLost?.Invoke(characterId);
            }
            else if (roll < danger)
            {
                // Death
                CharacterSystem.Instance.KillCharacter(characterId);
            }
            else
            {
                // Safe - get loot
                loot = GenerateLoot(location);
                foreach (var item in loot)
                    InventorySystem.Instance?.AddItem(item.id);
            }

            OnExplorationComplete?.Invoke(location, loot);
        }

        private float CalculateDanger(LocationData location, CharacterModel character, bool hasGasMask, bool hasFlashlight)
        {
            float baseDanger = location.baseDanger;
            float dayCoeff = SurvivalManager.Instance.CurrentDay * 0.5f;
            float difficultyCoeff = SurvivalManager.Instance.DifficultyLevel * 5f;
            float agilityBonus = character.GetTraitModifier(TraitEffectType.ExplorationRiskReduction) * 100f;
            float equipBonus = hasFlashlight ? 10f : 0f;

            return Mathf.Max(0, baseDanger + dayCoeff + difficultyCoeff - agilityBonus - equipBonus) / 100f;
        }

        private List<ItemData> GenerateLoot(LocationData location)
        {
            var loot = new List<ItemData>();
            foreach (var entry in location.lootTable)
            {
                if (Random.value < entry.weight)
                {
                    int amount = Random.Range(entry.minAmount, entry.maxAmount + 1);
                    for (int i = 0; i < amount; i++)
                        loot.Add(entry.item);
                }
            }
            return loot;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}