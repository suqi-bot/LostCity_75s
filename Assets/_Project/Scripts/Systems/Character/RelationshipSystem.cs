using System.Collections.Generic;
using UnityEngine;
using Last90.Data;

namespace Last90.Systems.Character
{
    public class RelationshipSystem : MonoBehaviour
    {
        public static RelationshipSystem Instance { get; private set; }

        private Dictionary<(CharacterID, CharacterID), float> _relationships = new();
        private const float MAX_RELATIONSHIP = 100f;
        private const float MIN_RELATIONSHIP = -100f;

        public event System.Action<CharacterID, CharacterID, float> OnRelationshipChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Initialize()
        {
            _relationships.Clear();
            var characters = CharacterSystem.Instance.GetAllCharacters();
            foreach (var a in characters)
            {
                foreach (var b in characters)
                {
                    if (a.Data.id != b.Data.id)
                    {
                        _relationships[(a.Data.id, b.Data.id)] = 50f;
                    }
                }
            }
        }

        public float GetRelationship(CharacterID from, CharacterID to)
        {
            return _relationships.TryGetValue((from, to), out float value) ? value : 50f;
        }

        public void ModifyRelationship(CharacterID from, CharacterID to, float amount)
        {
            var key = (from, to);
            if (!_relationships.ContainsKey(key))
                _relationships[key] = 50f;

            _relationships[key] = Mathf.Clamp(_relationships[key] + amount, MIN_RELATIONSHIP, MAX_RELATIONSHIP);
            OnRelationshipChanged?.Invoke(from, to, _relationships[key]);
        }

        public float GetTeamMorale()
        {
            float total = 0f;
            int count = 0;
            foreach (var kvp in _relationships)
            {
                total += kvp.Value;
                count++;
            }
            return count > 0 ? total / count : 50f;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}