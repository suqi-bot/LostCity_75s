using System;
using System.Collections.Generic;
using UnityEngine;
using Last90.Data;

namespace Last90.Systems
{
    public class CharacterSystem : MonoBehaviour
    {
        public static CharacterSystem Instance { get; private set; }

        [SerializeField] private CharacterData[] _characterData;

        private Dictionary<CharacterID, CharacterModel> _characters = new();

        public event Action<CharacterID> OnCharacterDied;
        public event Action<CharacterID, AttributeType, float> OnAttributeChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void InitializeCharacters()
        {
            _characters.Clear();
            foreach (var data in _characterData)
            {
                var model = new CharacterModel(data);
                _characters[data.id] = model;
            }
        }

        public CharacterModel GetCharacter(CharacterID id)
        {
            return _characters.TryGetValue(id, out var model) ? model : null;
        }

        public List<CharacterModel> GetAllCharacters()
        {
            return new List<CharacterModel>(_characters.Values);
        }

        public List<CharacterModel> GetAliveCharacters()
        {
            var alive = new List<CharacterModel>();
            foreach (var model in _characters.Values)
            {
                if (model.IsAlive) alive.Add(model);
            }
            return alive;
        }

        public int GetRescuedFamilyCount()
        {
            int count = 0;
            foreach (var model in _characters.Values)
            {
                if (model.IsAlive && model.Data.id != CharacterID.Father)
                    count++;
            }
            return count;
        }

        public void ApplyDailyConsumption()
        {
            foreach (var model in _characters.Values)
            {
                if (!model.IsAlive) continue;
                model.ApplyDailyConsumption();
            }
        }

        public void KillCharacter(CharacterID id)
        {
            if (_characters.TryGetValue(id, out var model))
            {
                model.IsAlive = false;
                OnCharacterDied?.Invoke(id);
            }
        }

        public bool AreAllDead()
        {
            foreach (var model in _characters.Values)
            {
                if (model.IsAlive) return false;
            }
            return true;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }

    [System.Serializable]
    public class CharacterModel
    {
        public CharacterData Data { get; private set; }
        public bool IsAlive { get; set; } = true;
        public bool IsRescued { get; set; } = false;

        public float Hunger { get; private set; }
        public float Thirst { get; private set; }
        public float Health { get; private set; }
        public float Sanity { get; private set; }
        public float Radiation { get; private set; }

        public List<TraitData> ActiveTraits { get; private set; } = new();

        public CharacterModel(CharacterData data)
        {
            Data = data;
            Hunger = data.baseHunger;
            Thirst = data.baseThirst;
            Health = data.baseHealth;
            Sanity = data.baseSanity;
            Radiation = data.baseRadiation;

            if (data.fixedTrait1 != null) ActiveTraits.Add(data.fixedTrait1);
            if (data.fixedTrait2 != null) ActiveTraits.Add(data.fixedTrait2);

            if (data.possibleRandomTraits.Length > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, data.possibleRandomTraits.Length);
                ActiveTraits.Add(data.possibleRandomTraits[randomIndex]);
            }
        }

        public void ApplyDailyConsumption()
        {
            float foodMod = GetTraitModifier(TraitEffectType.FoodConsumptionReduction);
            float waterMod = GetTraitModifier(TraitEffectType.WaterConsumptionReduction);

            Hunger -= 15f * (1f - foodMod);
            Thirst -= 20f * (1f - waterMod);
            Sanity -= 3f;

            if (Hunger < 20f) Health -= 5f;
            if (Thirst < 15f) Health -= 5f;

            Hunger = Mathf.Clamp(Hunger, 0f, 100f);
            Thirst = Mathf.Clamp(Thirst, 0f, 100f);
            Sanity = Mathf.Clamp(Sanity, 0f, 100f);
            Health = Mathf.Clamp(Health, 0f, 100f);

            if (Hunger <= 0 || Thirst <= 0 || Health <= 0)
            {
                IsAlive = false;
            }
        }

        public void ModifyAttribute(AttributeType type, float amount)
        {
            switch (type)
            {
                case AttributeType.Hunger: Hunger = Mathf.Clamp(Hunger + amount, 0f, 100f); break;
                case AttributeType.Thirst: Thirst = Mathf.Clamp(Thirst + amount, 0f, 100f); break;
                case AttributeType.Health: Health = Mathf.Clamp(Health + amount, 0f, 100f); break;
                case AttributeType.Sanity: Sanity = Mathf.Clamp(Sanity + amount, 0f, 100f); break;
                case AttributeType.Radiation: Radiation = Mathf.Clamp(Radiation + amount, 0f, 100f); break;
            }

            if (Health <= 0 || Hunger <= 0 || Thirst <= 0)
                IsAlive = false;
        }

        public float GetTraitModifier(TraitEffectType effectType)
        {
            float total = 0f;
            foreach (var trait in ActiveTraits)
            {
                foreach (var effect in trait.effects)
                {
                    if (effect.type == effectType)
                        total += effect.value;
                }
            }
            return total;
        }
    }
}