using UnityEngine;
using Last90.Data;

namespace Last90.Data
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "Last90/Item Data")]
    public class ItemData : ScriptableObject
    {
        public ItemID id;
        public string itemName;
        [TextArea(2, 4)] public string description;
        public Sprite icon;
        public ItemRarity rarity;
        public int stackLimit = 10;
        public int slotSize = 1;
        public float collectionWeight = 1f;
        public ItemEffect[] effects;
    }

    [System.Serializable]
    public class ItemEffect
    {
        public AttributeType attribute;
        public float value;
    }
}