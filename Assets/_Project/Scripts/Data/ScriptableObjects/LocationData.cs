using UnityEngine;
using Last90.Data;

namespace Last90.Data
{
    [CreateAssetMenu(fileName = "NewLocation", menuName = "Last90/Location Data")]
    public class LocationData : ScriptableObject
    {
        public LocationID id;
        public string locationName;
        [TextArea(2, 4)] public string description;
        public Sprite background;
        public int baseDanger = 20;
        public bool isUnlockedByDefault = false;
        public ItemID requiredUnlockItem;
        public LootEntry[] lootTable;
    }

    [System.Serializable]
    public class LootEntry
    {
        public ItemData item;
        public float weight;
        public int minAmount = 1;
        public int maxAmount = 1;
    }
}