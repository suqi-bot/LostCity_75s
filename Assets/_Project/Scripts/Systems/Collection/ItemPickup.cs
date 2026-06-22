using UnityEngine;
using Last90.Core;
using Last90.Data;

namespace Last90.Systems.Collection
{
    [RequireComponent(typeof(Collider2D))]
    public class ItemPickup : MonoBehaviour
    {
        [SerializeField] private ItemData _itemData;
        [SerializeField] private float _pickupDelay = 0.3f;
        [SerializeField] private GameObject _highlightEffect;

        private bool _isPickedUp = false;
        private float _pickupTimer = 0f;
        private bool _playerInRange = false;

        private void Update()
        {
            if (_isPickedUp) return;

            if (_playerInRange)
            {
                _pickupTimer += Time.deltaTime;
                if (_pickupTimer >= _pickupDelay)
                {
                    TryPickup();
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = true;
                _pickupTimer = 0f;
                if (_highlightEffect != null) _highlightEffect.SetActive(true);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = false;
                _pickupTimer = 0f;
                if (_highlightEffect != null) _highlightEffect.SetActive(false);
            }
        }

        public void TryPickup()
        {
            if (_isPickedUp) return;

            var inventory = InventorySystem.Instance;
            if (inventory == null) return;

            if (!inventory.CanAddItem(_itemData))
            {
                // Show full inventory warning
                return;
            }

            if (inventory.AddItem(_itemData.id))
            {
                _isPickedUp = true;
                EventBus.Publish(GameEvents.ITEM_PICKED_UP, _itemData.id);
                Destroy(gameObject);
            }
        }
    }
}