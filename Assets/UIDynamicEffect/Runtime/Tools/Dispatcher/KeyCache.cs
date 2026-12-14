


namespace UIDynamicEffect.Runtime
{
    internal static class KeyCache
    {
        public static readonly SignatureKey Void = new SignatureKey();
    }

    internal static class KeyCache<T1>
    {
        public static readonly SignatureKey Value = new SignatureKey(typeof(T1));
    }

    internal static class KeyCache<T1, T2>
    {
        public static readonly SignatureKey Value = new SignatureKey(typeof(T1), typeof(T2));
    }

    internal static class KeyCache<T1, T2, T3>
    {
        public static readonly SignatureKey Value = new SignatureKey(typeof(T1), typeof(T2), typeof(T3));
    }
}