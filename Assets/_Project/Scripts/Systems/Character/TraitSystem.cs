using System.Collections.Generic;
using UnityEngine;
using Last90.Data;

namespace Last90.Systems.Character
{
    public class TraitSystem : MonoBehaviour
    {
        public static TraitSystem Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public float GetMoveSpeedBonus(CharacterID characterId)
        {
            var character = CharacterSystem.Instance.GetCharacter(characterId);
            if (character == null) return 0f;
            return character.GetTraitModifier(TraitEffectType.MoveSpeedBonus);
        }

        public float GetCollectionEfficiencyBonus(CharacterID characterId)
        {
            var character = CharacterSystem.Instance.GetCharacter(characterId);
            if (character == null) return 0f;
            return character.GetTraitModifier(TraitEffectType.CollectionEfficiencyBonus);
        }

        public float GetFoodConsumptionReduction(CharacterID characterId)
        {
            var character = CharacterSystem.Instance.GetCharacter(characterId);
            if (character == null) return 0f;
            return character.GetTraitModifier(TraitEffectType.FoodConsumptionReduction);
        }

        public float GetWaterConsumptionReduction(CharacterID characterId)
        {
            var character = CharacterSystem.Instance.GetCharacter(characterId);
            if (character == null) return 0f;
            return character.GetTraitModifier(TraitEffectType.WaterConsumptionReduction);
        }

        public float GetMedicalKitBonus(CharacterID characterId)
        {
            var character = CharacterSystem.Instance.GetCharacter(characterId);
            if (character == null) return 0f;
            return character.GetTraitModifier(TraitEffectType.MedicalKitBonus);
        }

        public float GetExplorationRiskReduction(CharacterID characterId)
        {
            var character = CharacterSystem.Instance.GetCharacter(characterId);
            if (character == null) return 0f;
            return character.GetTraitModifier(TraitEffectType.ExplorationRiskReduction);
        }

        public bool HasTrait(CharacterID characterId, string traitId)
        {
            var character = CharacterSystem.Instance.GetCharacter(characterId);
            if (character == null) return false;
            return character.ActiveTraits.Exists(t => t.traitId == traitId);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}