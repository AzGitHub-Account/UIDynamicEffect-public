using System;
using UnityEngine;

namespace UIDynamicEffect.Runtime
{
    public abstract class SingletonBase<T> : IDisposable where T : class, new()
    {
        public static T Instance
        {
            get
            {
                if (_instance == null)
                    CreateInstance();

                return _instance;
            }
        }

        public static void DisposeInstance()
        {
            lock (_lock)
            {
                if (_instance == null) { return; }
                var disposable = _instance as SingletonBase<T>;
                try { disposable?.Dispose(); }
                finally { _instance = null; }
            }
        }

        private static T CreateInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new T();
                        (_instance as SingletonBase<T>)?.Init();
                    }
                }
            }
            return _instance;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void InitReset()
        {
            DisposeInstance();
        }

        public virtual void Dispose() { }
        protected virtual void Init() { InitFinish(); }
        protected virtual void InitFinish() { }
        private static readonly object _lock = new object();
        private static volatile T _instance;
    }
}