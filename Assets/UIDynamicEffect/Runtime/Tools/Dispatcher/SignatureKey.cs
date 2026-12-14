using System;

namespace UIDynamicEffect.Runtime
{
    internal readonly struct SignatureKey : IEquatable<SignatureKey>
    {
        private readonly Type[] _types;
        private readonly int _hash;
        public Type[] Types => _types ?? Type.EmptyTypes;

        public SignatureKey(params Type[] types)
        {
            _types = types ?? Type.EmptyTypes;
            var hc = new HashCode();
            foreach (var t in types)
                hc.Add(t);
            _hash = hc.ToHashCode();
        }

        public bool Equals(SignatureKey other)
        {
            if (Types.Length != other.Types.Length) return false;
            for (int i = 0; i < other.Types.Length; i++)
                if (Types[i] != other.Types[i]) return false;
            return true;
        }

        public override bool Equals(object obj) => obj != null && obj is SignatureKey k && Equals(k);

        public override int GetHashCode() => _hash;

        public override string ToString() =>
            Types.Length == 0 ? "void" : string.Join(", ", System.Linq.Enumerable.Select(Types, t => t.Name));
    }
}