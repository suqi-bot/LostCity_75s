using UnityEngine;
using Last90.Core;
using Last90.Data;

namespace Last90.Systems.Collection
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float _baseMoveSpeed = 5f;
        [SerializeField] private LayerMask _wallLayer;
        [SerializeField] private LayerMask _itemLayer;
        [SerializeField] private LayerMask _familyLayer;

        private Rigidbody2D _rb;
        private Vector2 _movement;
        private float _currentSpeedMultiplier = 1f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0;
            _rb.freezeRotation = true;
        }

        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.CollectionPhase) return;

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            _movement = new Vector2(h, v).normalized;

            _currentSpeedMultiplier = TimeManager.Instance.GetSpeedMultiplier();

            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
            {
                TryInteract();
            }
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance.CurrentState != GameState.CollectionPhase) return;

            Vector2 newPosition = _rb.position + _movement * _baseMoveSpeed * _currentSpeedMultiplier * Time.fixedDeltaTime;
            _rb.MovePosition(newPosition);
        }

        private void TryInteract()
        {
            // Try to pick up item
            Collider2D item = Physics2D.OverlapCircle(transform.position, 0.5f, _itemLayer);
            if (item != null)
            {
                var pickup = item.GetComponent<ItemPickup>();
                if (pickup != null)
                {
                    pickup.TryPickup();
                    return;
                }
            }

            // Try to rescue family
            Collider2D family = Physics2D.OverlapCircle(transform.position, 0.5f, _familyLayer);
            if (family != null)
            {
                var follow = family.GetComponent<FamilyFollow>();
                if (follow != null)
                {
                    follow.StartFollowing(transform);
                    return;
                }
            }

            // Try to enter shelter
            if (CollectionManager.Instance.IsPlayerNearShelter())
            {
                CollectionManager.Instance.EndCollection();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 0.5f);
        }
    }
}