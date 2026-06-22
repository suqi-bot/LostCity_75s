using UnityEngine;
using Last90.Data;

namespace Last90.Data
{
    [CreateAssetMenu(fileName = "NewCharacter", menuName = "Last90/Character Data")]
    public class CharacterData : ScriptableObject
    {
        public CharacterID id;
        public string characterName;
        [TextArea(2, 4)] public string description;
        public Sprite portrait;
        public Sprite portraitInjured;
        public Sprite portraitSick;

        [Header("Base Attributes")]
        public float baseHunger = 100f;
        public float baseThirst = 100f;
        public float baseHealth = 100f;
        public float baseSanity = 100f;
        public float baseRadiation = 0f;

        [Header("Fixed Traits")]
        public TraitData fixedTrait1;
        public TraitData fixedTrait2;

        [Header("Random Traits")]
        public TraitData[] possibleRandomTraits;

        [Header("Special")]
        public bool isPlayable = false;
        public float moveSpeedBonus = 0f;
        public int backpackSlotBonus = 0;
    }
}