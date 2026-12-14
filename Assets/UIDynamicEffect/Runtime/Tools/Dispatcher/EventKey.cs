using System;

namespace UIDynamicEffect.Runtime
{
    internal readonly struct EventKey : IEquatable<EventKey>
    {
        public readonly EventID Id;
        public readonly SignatureKey Sig;
        private readonly int _hash;

        public EventKey(EventID id, SignatureKey sig)
        {
            Id = id;
            Sig = sig;
            _hash = HashCode.Combine(id, sig);
        }

        public bool Equals(EventKey other)
            => Id == other.Id && Sig.Equals(other.Sig);

        public override bool Equals(object obj)
            => obj != null && obj is EventKey k && Equals(k);

        public override int GetHashCode() => _hash;

        public override string ToString() => $"{Id}({Sig})";
    }
}