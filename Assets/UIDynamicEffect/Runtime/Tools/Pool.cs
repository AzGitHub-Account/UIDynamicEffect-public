using System;
using System.Collections.Generic;
using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public class PoolElement
    {
        private Stack<IPoolElement> _elements;
        private int _getCount = 0;
        private int _recycleCount = 0;
        private int _newCount = 0;
        private int _dropCount = 0;
        private int _peakCount = 0;

        public void Init(int capacity)
        {
            if (_elements != null)
            {
                Log.Warn("PoolElement.Elements already exists!");
                return;
            }
            _elements = new Stack<IPoolElement>(capacity);
        }

        public void Recycle(IPoolElement element, int max)
        {
            if (element == null)
                return;

            _recycleCount++;
            element.Recycle();

            if (_elements.Count >= max)
            {
                _dropCount++;
                return;
            }

            _elements.Push(element);
            _peakCount = Mathf.Max(_peakCount, _elements.Count);
        }

        public T Get<T>() where T : class, IPoolElement, new()
        {
            IPoolElement element;
            if (!_elements.TryPop(out element))
            {
                element = new T();
                _newCount++;
            }

            _getCount++;
            return (T)element;
        }

        public int GetCount()
        {
            if (_elements == null)
                return 0;
            return _elements.Count;
        }

        public void GetInfo(System.Text.StringBuilder sb)
        {
            sb.Append("    Idle count=");
            sb.Append(GetCount());
            sb.Append("    get count=");
            sb.Append(_getCount);
            sb.Append("    recycle count=");
            sb.Append(_recycleCount);
            sb.Append("    new count=");
            sb.Append(_newCount);
            sb.Append("    drop count=");
            sb.Append(_dropCount);
            sb.Append("    <color=#B5CEA8>peak count=");
            sb.Append(_peakCount);
            sb.AppendLine("</color>");
        }

        public void Clear()
        {
            _elements.Clear();
        }
    }

    public class Pool : SingletonBase<Pool>
    {
        private static readonly Dictionary<Type, PoolElement> _pools = new Dictionary<Type, PoolElement>();

        // public void Recycle<T>(T element) where T : class, IPoolElement, new()
        public void Recycle<T>(T element) where T : class, IPoolElement
        {
            if (element == null) return;

            Type t = typeof(T);
            PoolElement pool;
            if (_pools.TryGetValue(t, out pool))
            {
                int max = PoolConfig.GetMaxCount(t);
                pool.Recycle(element, max);
            }
            else
                Log.Warn("[Pool] : The element was not obtained from the pool, yet it is being returned to pool." + t.Name);
        }

        public T Get<T>() where T : class, IPoolElement, new()
        {
            var type = typeof(T);
            PoolElement pool;
            if (!_pools.TryGetValue(type, out pool))
            {
                pool = new PoolElement();
                int capacity = PoolConfig.GetMaxCount(type);
                pool.Init(capacity);
                _pools.Add(type, pool);
                return pool.Get<T>();
            }

            if (pool != null)
                return pool.Get<T>();
            return new T();
        }

        public void LogPool()
        {
            if (DefineConfig.DEBUG)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.AppendLine("Pool Info:");
                foreach (var element in _pools)
                {
                    sb.Append(element.Key);
                    sb.Append(':');
                    // sb.AppendLine(element.Value.GetInfo());
                    element.Value.GetInfo(sb);
                }
                // sb.AppendLine($"{element.Key} : {element.Value.GetInfo()}");
                Log.Normal(sb.ToString());
            }
        }

        public void Clear<T>() where T : class, IPoolElement, new()
        {
            var t = typeof(T);
            PoolElement pool;
            if (_pools.TryGetValue(t, out pool))
                pool.Clear();
        }

        public void ClearAll()
        {
            foreach (var kv in _pools)
                kv.Value.Clear();

            _pools.Clear();
            PoolConfig.ClearCache();
        }
    }

    public static class PoolConfig
    {
        private static readonly Dictionary<Type, int> _maxCountCache = new Dictionary<Type, int>();
        public static int GetMaxCount(Type t)
        {
            int max;
            if (_maxCountCache.TryGetValue(t, out max))
                return max;

            foreach (var kv in MaxCount)
            {
                var Key = kv.Key;
                if (Key.IsAssignableFrom(t))
                {
                    max = kv.Value;
                    break;
                }
            }

            if (max <= 0)
                max = Const.POOL_ELEMENT_DEFAULT_MAX_COUNT;

            _maxCountCache.Add(t, max);
            return max;
        }

        public static void ClearCache()
        {
            _maxCountCache.Clear();
        }

        public static readonly Dictionary<Type, int> MaxCount = new Dictionary<Type, int>()
        {
            [typeof(DataEntity)] = 10,
            [typeof(DataMember)] = 15,
            [typeof(DataComponent)] = 20,
            [typeof(DataBehaviour)] = 80,   // 低频行为可能远低于这个值
        };
    }
}