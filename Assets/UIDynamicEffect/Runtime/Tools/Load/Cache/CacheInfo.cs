using System;

namespace UIDynamicEffect.Runtime
{
    public enum CacheType
    {
        Config,
        Curve,
    }

    public interface ICacheInfo
    {
        string Name { get; }
        Guid Id { get; }
        string RelativePath { get; }
        void Unload();
        bool IsExpired(long curr);
        bool IsLoadState(ConfigCacheLoadState loadState);
        void LogInfo(System.Text.StringBuilder sb, long now);
    }

    public class CacheInfo<T> : ICacheInfo where T : class
    {
        public T Get => _cache;
        public string Name => _name;
        public string RelativePath => _relativePath;
        public Guid Id => _guid;

        private readonly string _name;
        private readonly string _relativePath;
        private Guid _guid;
        private T _cache;
        private int _refCount = 0;
        private int _retryCount = 0;
        private Action<T> _complete;
        private int _completeVer;
        private bool _completeScheduled;
        private long _lastTimeStamp = long.MaxValue;
        private ConfigCacheLoadState _loadState = ConfigCacheLoadState.Init;

        public CacheInfo(string name, CacheType cacheType, Guid guid)
        {
            _name = name;
            _guid = guid;
            switch (cacheType)
            {
                case CacheType.Config:
                    _relativePath = ConstPath.GetConfigPath(name);
                    break;
                case CacheType.Curve:
                    _relativePath = ConstPath.GetCurvePath(name);
                    break;
                default: break;
            }
        }

        public void AddAction(Action<T> action)
        {
            if (action == null) { return; }

            _complete += action;
            _refCount++;
        }

        public void Update(T cache)
        {
            _cache = cache;
        }

        public void Load()
        {
            _loadState = ConfigCacheLoadState.Loading;
        }

        public void Loaded(T cache)
        {
            SetLoaded(cache);
            RequestComplete();
        }

        public void Complete() => RequestComplete();

        public void RequestComplete()
        {
            if (_completeScheduled) { return; }
            if (_complete == null) { return; }

            _completeScheduled = true;
            int ver = ++_completeVer;
            LoadDispatcher.Enqueue(() => FlushComplete(ver));
        }

        public bool LoadRetry()
            => ++_retryCount < 3;

        public bool Recycle()
        {
            _refCount--;
            if (_refCount == 0)
            {
                _lastTimeStamp = TimeUtils.GetNowTimeStamp();
                return true;
            }
            else if (_refCount < 0)
            {
                Log.Err("[CacheInfo] Recycle ref count err! negative value!" + _refCount);
                return true;
            }

            return false;
        }

        public void Unload()
        {
            _completeVer++;
            _completeScheduled = false;

            var complete = _complete;
            _complete = null;
            _refCount = 0;
            _loadState = ConfigCacheLoadState.Unload;
            _cache = null;
            _lastTimeStamp = long.MaxValue;

            if (complete == null) { return; }

            LoadDispatcher.Enqueue(() =>
            {
                try { complete.Invoke(null); }
                catch (Exception e) { Log.Err($"[CacheInfo] Unload callback threw: name={Name}\n{e}"); }
            });
        }

        public void LogInfo(System.Text.StringBuilder sb, long now)
        {
            sb.Append("name=");
            sb.Append(Name);
            sb.Append(",  type=");
            sb.Append(typeof(T));
            sb.Append(",  state=");
            sb.Append(_loadState);
            sb.Append(",  count=");
            sb.Append(_refCount);
            if (_refCount == 0)
            {
                sb.Append(", Idle=");
                sb.Append(now - _lastTimeStamp);
                sb.Append("s");
            }
            sb.AppendLine();
        }

        public bool IsLoadState(ConfigCacheLoadState loadState) => _loadState == loadState;

        public bool IsExpired(long curr)
            => _refCount == 0 &&
            _loadState != ConfigCacheLoadState.Loading &&                                   // 正在加载
            (_loadState == ConfigCacheLoadState.Unload ||                                   // 数据已卸载
            _loadState == ConfigCacheLoadState.Failed ||                                    // 加载失败的数据
            (_refCount <= 0 && curr - _lastTimeStamp > Const.CONFIGCACHE_UNLOAD_INTERVAL));    // 超过最长闲置时间

        private void SetLoaded(T cache)
        {
            _loadState = cache != null ?
                ConfigCacheLoadState.Loaded :
                ConfigCacheLoadState.Failed;
            Update(cache);
            // 回来后有正在引用才覆盖时间
            if (_refCount > 0)
                _lastTimeStamp = long.MaxValue;
        }

        private void FlushComplete(int ver)
        {
            if (ver != _completeVer) { return; }
            _completeScheduled = false;

            var complete = _complete;
            _complete = null;
            if (complete == null) return;

            try { complete.Invoke(_cache); }
            catch (Exception e) { Log.Err($"[CacheInfo] Complete threw: name={Name}\n{e}"); }
        }

#if UNITY_EDITOR
        internal void AddRef()
        {
            _refCount++;
        }

        internal void LoadedImmediate(T cache)
        {
            SetLoaded(cache);
            FlushCompleteImmediate();
        }

        internal void FlushCompleteImmediate()
        {
            _completeVer++;
            _completeScheduled = false;

            var complete = _complete;
            _complete = null;
            try { complete?.Invoke(_cache); }
            catch (Exception e) { Log.Err($"[CacheInfo] CompleteImmediate threw: name={Name}\n{e}"); }
        }
#endif
    }
}