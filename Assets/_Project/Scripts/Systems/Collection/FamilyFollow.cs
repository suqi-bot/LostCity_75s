using UnityEngine;
using Last90.Core;
using Last90.Data;

namespace Last90.Systems.Collection
{
    public class FamilyFollow : MonoBehaviour
    {
        [SerializeField] private CharacterID _characterId;
        [SerializeField] private float _followDistance = 1.5f;
        [SerializeField] private float _followSpeed = 3f;

        private Transform _leader;
        private bool _isFollowing = false;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (!_isFollowing || _leader == null) return;

            Vector2 direction = (_leader.position - transform.position).normalized;
            float distance = Vector2.Distance(transform.position, _leader.position);

            if (distance > _followDistance)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    _leader.position,
                    _followSpeed * Time.deltaTime
                );
            }
        }

        public void StartFollowing(Transform leader)
        {
            _leader = leader;
            _isFollowing = true;
            EventBus.Publish(GameEvents.FAMILY_RESCUED, _characterId);
        }

        public void StopFollowing()
        {
            _leader = null;
            _isFollowing = false;
        }

        public CharacterID GetCharacterId() => _characterId;
        public bool IsFollowing() => _isFollowing;
    }
}