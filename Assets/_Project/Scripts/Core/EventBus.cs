using System;
using System.Collections.Generic;

namespace Last90.Core
{
    public static class EventBus
    {
        private static readonly Dictionary<string, List<Action<object>>> _listeners = new();

        public static void Subscribe(string eventName, Action<object> callback)
        {
            if (!_listeners.ContainsKey(eventName))
                _listeners[eventName] = new List<Action<object>>();
            _listeners[eventName].Add(callback);
        }

        public static void Unsubscribe(string eventName, Action<object> callback)
        {
            if (_listeners.ContainsKey(eventName))
                _listeners[eventName].Remove(callback);
        }

        public static void Publish(string eventName, object data = null)
        {
            if (!_listeners.ContainsKey(eventName)) return;
            foreach (var callback in _listeners[eventName])
                callback?.Invoke(data);
        }

        public static void Clear()
        {
            _listeners.Clear();
        }
    }

    public static class GameEvents
    {
        // Collection Phase
        public const string COLLECTION_START = "collection_start";
        public const string COLLECTION_END = "collection_end";
        public const string ITEM_PICKED_UP = "item_picked_up";
        public const string FAMILY_RESCUED = "family_rescued";

        // Survival Phase
        public const string DAY_START = "day_start";
        public const string DAY_END = "day_end";
        public const string RESOURCE_ALLOCATED = "resource_allocated";
        public const string STATUS_CHANGED = "status_changed";

        // Character
        public const string CHARACTER_DIED = "character_died";
        public const string TRAIT_TRIGGERED = "trait_triggered";
        public const string MUTATION_PROGRESS = "mutation_progress";

        // Events
        public const string EVENT_TRIGGERED = "event_triggered";
        public const string EVENT_CHOICE_MADE = "event_choice_made";
        public const string CHAIN_EVENT_PENDING = "chain_event_pending";

        // Endings
        public const string ENDING_CHECK = "ending_check";
        public const string GAME_OVER = "game_over";

        // Timeline
        public const string BRANCH_SELECTED = "branch_selected";
    }
}