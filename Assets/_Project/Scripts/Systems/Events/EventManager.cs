using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Last90.Data;

namespace Last90.Systems.Events
{
    public class EventManager : MonoBehaviour
    {
        public static EventManager Instance { get; private set; }

        [SerializeField] private EventData[] _allEvents;
        private Dictionary<string, EventData> _eventLookup = new();
        private HashSet<string> _triggeredEvents = new();
        private HashSet<string> _globalFlags = new();
        private List<PendingEvent> _pendingEvents = new();

        private struct PendingEvent
        {
            public string eventId;
            public int triggerDay;
        }

        public event System.Action<EventData> OnEventTriggered;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            foreach (var evt in _allEvents)
                _eventLookup[evt.eventId] = evt;
        }

        public void CheckForEvents(int currentDay)
        {
            // Check pending events
            var toTrigger = new List<string>();
            foreach (var pending in _pendingEvents)
            {
                if (currentDay >= pending.triggerDay)
                {
                    toTrigger.Add(pending.eventId);
                }
            }
            foreach (var id in toTrigger)
            {
                _pendingEvents.RemoveAll(p => p.eventId == id);
                TriggerEvent(id);
            }

            // Random event chance
            if (Random.value < 0.4f)
            {
                var possibleEvents = GetPossibleEvents(currentDay);
                if (possibleEvents.Count > 0)
                {
                    int index = Random.Range(0, possibleEvents.Count);
                    TriggerEvent(possibleEvents[index].eventId);
                }
            }
        }

        private List<EventData> GetPossibleEvents(int currentDay)
        {
            var possible = new List<EventData>();
            foreach (var evt in _allEvents)
            {
                if (evt.minDay <= currentDay && evt.maxDay >= currentDay &&
                    !_triggeredEvents.Contains(evt.eventId) &&
                    CheckConditions(evt))
                {
                    possible.Add(evt);
                }
            }
            return possible;
        }

        private bool CheckConditions(EventData evt)
        {
            foreach (var condition in evt.conditions)
            {
                switch (condition.type)
                {
                    case EventConditionType.FlagCheck:
                        if (!string.IsNullOrEmpty(condition.requiredFlag) &&
                            !_globalFlags.Contains(condition.requiredFlag))
                            return false;
                        break;
                    case EventConditionType.CharacterAlive:
                        var character = CharacterSystem.Instance.GetCharacter(
                            (CharacterID)System.Enum.Parse(typeof(CharacterID), condition.targetId));
                        if (character == null || !character.IsAlive) return false;
                        break;
                }
            }
            return true;
        }

        public void TriggerEvent(string eventId)
        {
            if (!_eventLookup.TryGetValue(eventId, out var evt)) return;
            _triggeredEvents.Add(eventId);
            OnEventTriggered?.Invoke(evt);
        }

        public void MakeChoice(EventData evt, int choiceIndex)
        {
            if (choiceIndex < 0 || choiceIndex >= evt.choices.Length) return;
            var choice = evt.choices[choiceIndex];

            // Apply effects
            foreach (var effect in choice.effects)
            {
                ApplyEffect(effect);
            }

            // Set flags
            foreach (var flag in choice.setFlags)
                _globalFlags.Add(flag);

            // Remove flags
            foreach (var flag in choice.removeFlags)
                _globalFlags.Remove(flag);

            // Schedule follow-up events
            foreach (var followUpId in evt.chainFollowUpIds)
            {
                _pendingEvents.Add(new PendingEvent
                {
                    eventId = followUpId,
                    triggerDay = SurvivalManager.Instance.CurrentDay + Random.Range(1, 5)
                });
            }
        }

        private void ApplyEffect(EventEffect effect)
        {
            switch (effect.type)
            {
                case EventEffectType.AttributeChange:
                    var character = CharacterSystem.Instance.GetCharacter(
                        (CharacterID)System.Enum.Parse(typeof(CharacterID), effect.targetId));
                    character?.ModifyAttribute((AttributeType)System.Enum.Parse(typeof(AttributeType), effect.targetId), effect.value);
                    break;
                case EventEffectType.ItemAdd:
                    InventorySystem.Instance?.AddItem((ItemID)System.Enum.Parse(typeof(ItemID), effect.targetId), (int)effect.value);
                    break;
                case EventEffectType.ItemRemove:
                    InventorySystem.Instance?.RemoveItem((ItemID)System.Enum.Parse(typeof(ItemID), effect.targetId), (int)effect.value);
                    break;
            }
        }

        public bool HasFlag(string flag) => _globalFlags.Contains(flag);

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}