using System;
using System.Collections.Generic;

namespace UIDynamicEffect.Runtime
{
    public class CacheInfoTable
    {
        private readonly Dictionary<Guid, ICacheInfo> _byId = new();
        private readonly Dictionary<string, Guid> _names = new();
        private readonly List<string> _waitRemove = new();

        public CacheInfo<T> Get<T>(string name)
            where T : class
        {
            if (_names.TryGetValue(name, out Guid guid))
                return Get<T>(guid);
            return null;
        }

        public CacheInfo<T> Get<T>(Guid guid)
            where T : class
        {
            if (_byId.TryGetValue(guid, out ICacheInfo cacheInfo))
                return (CacheInfo<T>)cacheInfo;
            return null;
        }

        public CacheInfo<T> Add<T>(string name, CacheType cacheType)
            where T : class
        {
            if (_names.ContainsKey(name))
                return Get<T>(name);

            Guid guid = Guid.NewGuid();
            var cacheInfo = new CacheInfo<T>(name, cacheType, guid);
            _byId[guid] = cacheInfo;
            _names[name] = guid;
            return cacheInfo;
        }

        private void Remove(string name)
        {
            if (!string.IsNullOrEmpty(name) && _names.TryGetValue(name, out Guid guid))
            {
                _byId.Remove(guid);
                _names.Remove(name);
            }
        }

        private void Remove<T>(CacheInfo<T> cacheInfo)
            where T : class
        {
            Remove(cacheInfo.Name);
        }

        public void Unload<T>(string name)
            where T : class
        {
            CacheInfo<T> cacheInfo = Get<T>(name);
            if (cacheInfo == null) return;
            cacheInfo.Unload();
            Remove(cacheInfo);
        }

        public void Unload<T>(Guid guid)
            where T : class
        {
            CacheInfo<T> cacheInfo = Get<T>(guid);
            if (cacheInfo == null) return;
            cacheInfo.Unload();
            Remove(cacheInfo);
        }

        public bool AutoUnload(long curr)
        {
            _waitRemove.Clear();
            foreach (var kv in _byId)
            {
                var cacheInfo = kv.Value;
                if (cacheInfo.IsExpired(curr))
                {
                    _waitRemove.Add(cacheInfo.Name);
                    cacheInfo.Unload();
                }
            }
            if (_waitRemove.Count > 0)
            {
                for (int i = 0; i < _waitRemove.Count; i++)
                    Remove(_waitRemove[i]);
                _waitRemove.Clear();
            }
            return _byId.Count <= 0;
        }

        public void Clear()
        {
            foreach (var cacheInfo in _byId)
                cacheInfo.Value.Unload();
            _byId.Clear();
            _names.Clear();
        }

        public void LogInfo(System.Text.StringBuilder sb, long now)
        {
            foreach (var kv in _byId)
                kv.Value.LogInfo(sb, now);
        }
    }
}