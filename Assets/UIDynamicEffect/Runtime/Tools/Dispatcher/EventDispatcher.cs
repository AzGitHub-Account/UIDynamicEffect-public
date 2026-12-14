using System;
using System.Collections.Generic;

namespace UIDynamicEffect.Runtime
{
    public sealed class EventDispatcher : SingletonBase<EventDispatcher>
    {
        private readonly Dictionary<EventKey, HandlerSlot> _registry = new();
        private readonly object _lock = new();
        private readonly IEventErrorHandler _errorHandler;

        public EventDispatcher() : this(null) { }

        public EventDispatcher(IEventErrorHandler errorHandler = null)
            => _errorHandler = errorHandler ?? new EventErrorHandler();

        public ISubscriptionToken Subscribe(EventID id, Action handler, object owner = null, int priority = 0, bool once = false)
            => Add(id, KeyCache.Void, handler, owner, priority, once);

        public ISubscriptionToken Subscribe<T1>(EventID id, Action<T1> handler, object owner = null, int priority = 0, bool once = false)
            => Add(id, KeyCache<T1>.Value, handler, owner, priority, once);

        public ISubscriptionToken Subscribe<T1, T2>(EventID id, Action<T1, T2> handler, object owner = null, int priority = 0, bool once = false)
            => Add(id, KeyCache<T1, T2>.Value, handler, owner, priority, once);

        public ISubscriptionToken Subscribe<T1, T2, T3>(EventID id, Action<T1, T2, T3> handler, object owner = null, int priority = 0, bool once = false)
            => Add(id, KeyCache<T1, T2, T3>.Value, handler, owner, priority, once);

        public ISubscriptionToken SubscribeOnce(EventID id, Action handler, object owner = null, int priority = 0)
            => Subscribe(id, handler, owner, priority, once: true);

        public ISubscriptionToken SubscribeOnce<T1>(EventID id, Action<T1> handler, object owner = null, int priority = 0)
            => Subscribe(id, handler, owner, priority, once: true);

        public ISubscriptionToken SubscribeOnce<T1, T2>(EventID id, Action<T1, T2> handler, object owner = null, int priority = 0)
            => Subscribe(id, handler, owner, priority, once: true);

        public ISubscriptionToken SubscribeOnce<T1, T2, T3>(EventID id, Action<T1, T2, T3> handler, object owner = null, int priority = 0)
            => Subscribe(id, handler, owner, priority, once: true);

        public void Publish(EventID id)
        {
            var key = new EventKey(id, KeyCache.Void);
            if (!_registry.TryGetValue(key, out var slot)) return;
            var snapshot = slot.Snapshot;
            for (int i = 0; i < snapshot.Length; i++)
            {
                var sub = snapshot[i];
                if (!Subscription.TryEnter(sub)) continue;
                try { ((Action)sub.Handler)(); }
                catch (Exception ex) { _errorHandler.HandleError(id, ex, sub.Handler); }
            }
        }

        public void Publish<T1>(EventID id, T1 a0)
        {
            var key = new EventKey(id, KeyCache<T1>.Value);
            if (!_registry.TryGetValue(key, out var slot)) return;
            var snapshot = slot.Snapshot;
            for (int i = 0; i < snapshot.Length; i++)
            {
                var sub = snapshot[i];
                if (!Subscription.TryEnter(sub)) continue;
                try { ((Action<T1>)sub.Handler)(a0); }
                catch (Exception ex) { _errorHandler.HandleError(id, ex, sub.Handler); }
            }
        }

        public void Publish<T1, T2>(EventID id, T1 a0, T2 a1)
        {
            var key = new EventKey(id, KeyCache<T1, T2>.Value);
            if (!_registry.TryGetValue(key, out var slot)) return;
            var snapshot = slot.Snapshot;
            for (int i = 0; i < snapshot.Length; i++)
            {
                var sub = snapshot[i];
                if (!Subscription.TryEnter(sub)) continue;
                try { ((Action<T1, T2>)sub.Handler)(a0, a1); }
                catch (Exception ex) { _errorHandler.HandleError(id, ex, sub.Handler); }
            }
        }

        public void Publish<T1, T2, T3>(EventID id, T1 a0, T2 a1, T3 a2)
        {
            var key = new EventKey(id, KeyCache<T1, T2, T3>.Value);
            if (!_registry.TryGetValue(key, out var slot)) return;
            var snapshot = slot.Snapshot;
            for (int i = 0; i < snapshot.Length; i++)
            {
                var sub = snapshot[i];
                if (!Subscription.TryEnter(sub)) continue;
                try { ((Action<T1, T2, T3>)sub.Handler)(a0, a1, a2); }
                catch (Exception ex) { _errorHandler.HandleError(id, ex, sub.Handler); }
            }
        }

        public void Unsubscribe(ISubscriptionToken token) => token?.Dispose();

        public void UnsubscribeAll(object owner)
        {
            lock (_lock)
            {
                foreach (var slot in _registry.Values)
                    slot.RemoveWhere(s => ReferenceEquals(s.Owner, owner));
            }
        }

        public int Count(EventID id)
        {
            lock (_lock)
            {
                int total = 0;
                foreach (var pair in _registry)
                    if (pair.Key.Id == id) total += pair.Value.Count;
                return total;
            }
        }

        public void Clear()
        {
            lock (_lock) _registry.Clear();
        }

        private ISubscriptionToken Add(EventID id, SignatureKey key, Delegate handler, object owner, int priority, bool once)
        {
#if UNITY_EDITOR
            EnsureSignature(id, key);
#endif
            var sub = new Subscription(owner, priority, once, handler);
            var eventKey = new EventKey(id, key);
            lock (_lock)
            {
                if (!_registry.TryGetValue(eventKey, out var slot))
                {
                    slot = new HandlerSlot();
                    _registry[eventKey] = slot;
                }
                slot.Add(sub);
            }
            sub.Bind(this, id, key);
            return sub;
        }

        internal void RemoveCore(EventID id, SignatureKey key, Subscription sub)
        {
            lock (_lock)
            {
                var eventKey = new EventKey(id, key);
                if (!_registry.TryGetValue(eventKey, out var slot)) return;
                if (!slot.Remove(sub)) return;
                if (slot.Count == 0) _registry.Remove(eventKey);
            }
        }

#if UNITY_EDITOR
        private readonly Dictionary<EventID, SignatureKey> _signatures = new();

        private void EnsureSignature(EventID id, SignatureKey key)
        {
            if (_signatures.TryGetValue(id, out var existing))
            {
                if (!existing.Equals(key))
                {
                    throw new InvalidOperationException(
                        $"[EventDispatcher] Event {id} 签名冲突: \n" +
                        $" 首次订阅: ({existing})\n" +
                        $" 本次订阅: ({key})\n" +
                        $" 同EventID可能混用了不同的Subscript重载,或不同参数的事件复用了同一个EventID."
                    );
                }
                else _signatures[id] = key;
            }
        }
#endif
    }
}