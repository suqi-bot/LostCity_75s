using System;
using System.Collections.Generic;
using UnityEngine;
using Last90.Data;

namespace Last90.Systems
{
    public class InventorySystem : MonoBehaviour
    {
        public static InventorySystem Instance { get; private set; }

        [SerializeField] private int _baseCapacity = 8;
        private Dictionary<ItemID, int> _items = new();
        private int _usedSlots = 0;

        public event Action OnInventoryChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public int GetCapacity()
        {
            int familySlots = CharacterSystem.Instance?.GetRescuedFamilyCount() * 2 ?? 0;
            return _baseCapacity - familySlots;
        }

        public int GetUsedSlots() => _usedSlots;

        public bool CanAddItem(ItemData item)
        {
            return _usedSlots + item.slotSize <= GetCapacity();
        }

        public bool AddItem(ItemID itemId, int amount = 1)
        {
            if (_items.ContainsKey(itemId))
            {
                _items[itemId] += amount;
            }
            else
            {
                _items[itemId] = amount;
                _usedSlots += 1;
            }
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool RemoveItem(ItemID itemId, int amount = 1)
        {
            if (!_items.ContainsKey(itemId) || _items[itemId] < amount)
                return false;

            _items[itemId] -= amount;
            if (_items[itemId] <= 0)
            {
                _items.Remove(itemId);
                _usedSlots -= 1;
            }
            OnInventoryChanged?.Invoke();
            return true;
        }

        public int GetItemCount(ItemID itemId)
        {
            return _items.TryGetValue(itemId, out int count) ? count : 0;
        }

        public bool HasItem(ItemID itemId)
        {
            return _items.ContainsKey(itemId) && _items[itemId] > 0;
        }

        public Dictionary<ItemID, int> GetAllItems()
        {
            return new Dictionary<ItemID, int>(_items);
        }

        public void Clear()
        {
            _items.Clear();
            _usedSlots = 0;
            OnInventoryChanged?.Invoke();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}