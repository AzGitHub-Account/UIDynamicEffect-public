using System;
using System.Threading;


namespace UIDynamicEffect.Runtime
{
    public interface ISubscriptionToken : IDisposable { }

    internal sealed class Subscription : ISubscriptionToken
    {
        public readonly object Owner;
        public readonly int Priority;
        public readonly bool Once;
        public readonly Delegate Handler;
        public int Executed;

        private EventDispatcher _dispatcher;
        private EventID _id;
        private SignatureKey _key;
        private int _disposed;

        public Subscription(object owner, int priority, bool once, Delegate handler)
        {
            Owner = owner;
            Priority = priority;
            Once = once;
            Handler = handler;
        }

        internal void Bind(EventDispatcher dispatcher, EventID id, SignatureKey key)
        {
            _dispatcher = dispatcher;
            _id = id;
            _key = key;
        }

        public static bool TryEnter(Subscription sub) =>
            !sub.Once || Interlocked.Exchange(ref sub.Executed, 1) == 0;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 1) return;
            _dispatcher?.RemoveCore(_id, _key, this);
        }
    }
}