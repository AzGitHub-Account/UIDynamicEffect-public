// 运行时配置数据缓存

using System;
using System.Collections.Generic;

namespace UIDynamicEffect.Runtime
{
    public class ConfigCache : SingletonBase<ConfigCache>
    {
        private readonly Dictionary<Type, CacheInfoTable> _tables = new();
        private readonly List<Type> _waitRemove = new();

        /// <summary>
        /// 异步加载
        /// </summary>
        /// <returns>Guid同步返回, action异步执行, 调用方action执行前一定有Guid, 释放时可用</returns>
        public Guid LoadAsync<T>(string name, CacheType cacheType, Action<T> action)
            where T : class
        {
            name = GetName(name);
            if (string.IsNullOrEmpty(name))
            {
                // action(null);
                LoadDispatcher.Enqueue(() => SafeInvoke(action, null));
                return default;
            }

            var cacheInfo = GetOrCreate<T>(name, cacheType);
            // 未知原因引起cacheInfo查找失败
            if (cacheInfo == null)
            {
                Log.Err("[ConfigCache] Create failed, err: unknown.");
                LoadDispatcher.Enqueue(() => SafeInvoke(action, null));
                return default;
            }
            cacheInfo.AddAction(action);

            if (cacheInfo.IsLoadState(ConfigCacheLoadState.Loaded) ||
                cacheInfo.IsLoadState(ConfigCacheLoadState.Failed))
            {
                cacheInfo.Complete();
            }
            else if (cacheInfo.IsLoadState(ConfigCacheLoadState.Loading))
            {
                // 已在加载中
            }
            else
                StartRequest<T>(cacheInfo);

            return cacheInfo.Id;
        }

        private void StartRequest<T>(CacheInfo<T> cacheInfo)
            where T : class
        {
            if (cacheInfo == null) return;

            cacheInfo.Load();
            ConfigLoad.LoadDataAsync<T>(cacheInfo.RelativePath, (data, error) =>
            {
                // 完成
                if (data != null || cacheInfo.IsLoadState(ConfigCacheLoadState.Unload))
                {
                    cacheInfo.Loaded(data);
                    return;
                }

                // 失败重试
                if (ShouldRetry(error) && cacheInfo.LoadRetry())
                {
                    StartRequest<T>(cacheInfo);
                    return;
                }

                // 失败
                cacheInfo.Loaded(null);
            });
        }

#if UNITY_EDITOR
        public T LoadSync<T>(string name, CacheType cacheType)
            where T : class
        {
            name = GetName(name);
            if (string.IsNullOrEmpty(name)) return null;

            CacheInfo<T> cacheInfo = GetOrCreate<T>(name, cacheType);
            if (cacheInfo.IsLoadState(ConfigCacheLoadState.Loaded) ||
                cacheInfo.IsLoadState(ConfigCacheLoadState.Failed))
            {
                cacheInfo.AddRef();
                return cacheInfo.Get;
            }

            cacheInfo.Load();
            T info = ConfigLoad.LoadDataSync<T>(cacheInfo.RelativePath);
            cacheInfo.LoadedImmediate(info);
            cacheInfo.AddRef();
            return info;            // cacheInfo.Get
        }

        public void ReloadSync<T>(string name)
            where T : class
        {
            name = GetName(name);
            if (string.IsNullOrEmpty(name)) return;

            CacheInfo<T> cacheInfo = Get<T>(name);
            if (cacheInfo != null)
            {
                T info = ConfigLoad.LoadDataSync<T>(cacheInfo.RelativePath);
                cacheInfo.Update(info);
            }
        }
#endif

        public void Recycle<T>(string name)
            where T : class
        {
            name = GetName(name);
            CacheInfo<T> cacheInfo = Get<T>(name);
            if (cacheInfo != null)
                cacheInfo.Recycle();
        }

        public void Recycle<T>(Guid guid)
            where T : class
        {
            CacheInfo<T> cacheInfo = Get<T>(guid);
            if (cacheInfo != null)
                cacheInfo.Recycle();
        }

        public void AutoUnload()
        {
            _waitRemove.Clear();

            long curr = TimeUtils.GetNowTimeStamp();
            foreach (var table in _tables)
                if (table.Value.AutoUnload(curr))
                    _waitRemove.Add(table.Key);

            int count = _waitRemove.Count;
            if (count <= 0) return;

            for (int i = 0; i < count; i++)
                _tables.Remove(_waitRemove[i]);
            _waitRemove.Clear();
        }

        public void Unload<T>(string name)
            where T : class
        {
            name = GetName(name);
            if (string.IsNullOrEmpty(name)) return;
            Type t = typeof(T);
            if (_tables.TryGetValue(t, out CacheInfoTable table))
                table.Unload<T>(name);
        }

        public void Unload<T>(Guid guid)
            where T : class
        {
            Type t = typeof(T);
            if (_tables.TryGetValue(t, out CacheInfoTable table))
                table.Unload<T>(guid);
        }

        public void Clear()
        {
            foreach (var table in _tables)
                table.Value.Clear();
            _tables.Clear();
        }

        public static string GetName(string name)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;
            return name.Replace("(Clone)", "").Trim().ToLower();
        }

        public void LogAllInfo()
        {
            if (DefineConfig.DEBUG)
            {
                long now = TimeUtils.GetNowTimeStamp();
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.AppendLine("[ConfigCache AllInfo]:");
                foreach (var kv in _tables)
                    kv.Value.LogInfo(sb, now);
                Log.Normal(sb.ToString());
            }
        }

        private CacheInfo<T> GetOrCreate<T>(string name, CacheType cacheType)
            where T : class
        {
            CacheInfo<T> cacheInfo = Get<T>(name);
            if (cacheInfo == null)
                cacheInfo = Add<T>(name, cacheType);
            return cacheInfo;
        }

        private CacheInfo<T> Get<T>(string name)
            where T : class
        {
            Type t = typeof(T);
            if (_tables.TryGetValue(t, out var table))
                return table.Get<T>(name);
            return null;
        }

        private CacheInfo<T> Get<T>(Guid guid)
            where T : class
        {
            Type t = typeof(T);
            if (_tables.TryGetValue(t, out var table))
                return table.Get<T>(guid);
            return null;
        }

        private CacheInfo<T> Add<T>(string name, CacheType cacheType)
            where T : class
        {
            Type t = typeof(T);
            if (_tables.TryGetValue(t, out CacheInfoTable table))
                return table.Add<T>(name, cacheType);

            table = new CacheInfoTable();
            CacheInfo<T> cacheInfo = table.Add<T>(name, cacheType);
            _tables.Add(t, table);
            return cacheInfo;
        }

        private static void SafeInvoke<T>(Action<T> action, T cache)
            where T : class
        {
            if (action == null) { return; }
            try { action(cache); }
            catch (Exception e) { Log.Err($"[ConfigCache] callback threw:\n{e}"); }
        }

        private static bool ShouldRetry(LoadError error) => error switch
        {
            LoadError.Timeout => true,
            LoadError.Network => true,
            LoadError.NotFound => false,
            _ => false
        };
    }
    public enum ConfigCacheLoadState { Init = 1, Loading, Loaded, Failed, Unload, }
}