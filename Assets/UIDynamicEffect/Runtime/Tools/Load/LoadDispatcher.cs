using System;
using System.Collections.Generic;

namespace UIDynamicEffect.Runtime
{
    internal static class LoadDispatcher
    {
        private const int MAX_PER_PUMP = 64;            // 单帧预算

        private static readonly Queue<Action> _toRun = new Queue<Action>(64);
        private static readonly Queue<Action> _staged = new Queue<Action>(64);
        private static readonly object _lock = new object();
        private static volatile bool _pumping;
        private static int _mainThreadId = -1;

        public static void MarkMainThread()
        {
            if (_mainThreadId == -1) _mainThreadId = Environment.CurrentManagedThreadId;
        }

        public static bool IsMainThread
            => _mainThreadId == -1 || _mainThreadId == Environment.CurrentManagedThreadId;

        /// <summary>线程安全入队; 执行一律发生在主线程Pump中.</summary>
        public static void Enqueue(Action action)
        {
            if (action == null) { return; }
            lock (_lock)
            {
                if (_pumping) { _staged.Enqueue(action); }
                else { _toRun.Enqueue(action); }
            }
        }

        /// <summary>主线程每帧调用一次. </summary>
        public static void Pump()
        {
            if (_pumping) { return; }               // 回调中触发Pump直接忽略
            MarkMainThread();

            int budget;
            lock (_lock)
            {
                if (_toRun.Count == 0 && _staged.Count == 0) { return; }
                budget = MAX_PER_PUMP;
            }

            _pumping = true;
            try
            {
                while (budget-- > 0)
                {
                    Action action;
                    lock (_lock)
                    {
                        if (_toRun.Count == 0) { break; }
                        action = _toRun.Dequeue();
                    }
                    SafeInvoke(action);
                }
            }
            finally
            {
                lock (_lock)
                {
                    _pumping = false;
                    // 追加执行期间累加的action
                    while (_staged.Count > 0) { _toRun.Enqueue(_staged.Dequeue()); }
                }
            }
        }

        public static void Clear()
        {
            lock (_lock)
            {
                _toRun.Clear();
                _staged.Clear();
            }
        }

        private static void SafeInvoke(Action action)
        {
            try { action(); }
            catch (Exception e) { Log.Err($"[LoadDispatcher] callback threw:\n{e}"); }
        }
    }
}