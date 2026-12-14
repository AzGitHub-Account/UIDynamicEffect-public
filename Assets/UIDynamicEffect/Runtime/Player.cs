using UnityEngine;
using System.Text;
using System;


namespace UIDynamicEffect.Runtime
{
    public class Player
    {
        public int Id => _id;
        public bool TargetValid => _target != null;

        private readonly int _id;
        private readonly string _name;
        private readonly Transform _target;

        private readonly LogicGraphBuilder _builder;
        private Entity _entity;
        private DataEntity _dataEntity;
        private Guid? _dataGuid = null;
        private ConfigCacheLoadState _loadState;
        private bool _valid => _loadState == ConfigCacheLoadState.Loaded && _entity != null;

        public Player(Transform transform, ILogicFactory factory, ITransformResolver resolver)
        {
            _id = FindTool.GetRuntimeId(transform);
            _target = transform;
            _loadState = ConfigCacheLoadState.Init;
            if (_target != null)
                _name = ConfigCache.GetName(_target.name);
            _builder = new LogicGraphBuilder(factory, resolver);
        }

#if UNITY_EDITOR
        private bool _isEditorData = false;
        public Player(Transform transform, DataEntity dataEntity, ILogicFactory factory, ITransformResolver resolver)
            : this(transform, factory, resolver)
        {
            _isEditorData = true;
            _loadState = ConfigCacheLoadState.Loaded;
            BindEntity(dataEntity);
        }

        public void RefreshData(DataEntity dataEntity)
        {
            if (_entity != null)
                _builder.Release(_entity);
            _loadState = ConfigCacheLoadState.Loaded;
            BindEntity(dataEntity);
        }
#endif

        public void Update(float deltaTime)
        {
            if (_entity != null && _valid)
                _entity.Update(deltaTime);
        }

        public int LoadAsync()
        {
            if (_target == null) return Const.INVALID_RUNTIME_ID;
            if (_loadState == ConfigCacheLoadState.Init ||
                _loadState == ConfigCacheLoadState.Unload)
            {
                _loadState = ConfigCacheLoadState.Loading;
                _dataGuid = ConfigCache.Instance.LoadAsync<DataEntity>(_name, CacheType.Config, (data) =>
                {
                    if (data == null)
                    {
                        // 只改状态，回收本次结果
                        _loadState = ConfigCacheLoadState.Unload;
                        Cancel();
                        return;
                    }
                    switch (_loadState)
                    {
                        case ConfigCacheLoadState.Init:      // 异常,目前设计中仅进行构造时才会是Init
                            break;
                        case ConfigCacheLoadState.Loading:
                            _loadState = ConfigCacheLoadState.Loaded;
                            DataEntity dataEntity = UnionFactory.CloneDataEntity(data);
                            BindEntity(dataEntity);
                            break;
                        case ConfigCacheLoadState.Loaded:
                        case ConfigCacheLoadState.Unload:
                            // 异常状态，仅回收本次结果
                            Cancel();
                            break;
                        default: break;
                    }
                });
                // 加载时缓存命中的情况下是同步回调, 早于_dataGuid的赋值, 这里同步判断一次数据有效性, 避免Recycle时重复回收
                if (_loadState == ConfigCacheLoadState.Unload)
                    _dataGuid = null;
            }
            else if (_loadState == ConfigCacheLoadState.Loaded)
                Log.Warn("[Player] Player was loaded! name=" + _name);
            return Id;
        }

        private void Recycle()
        {
#if UNITY_EDITOR
            if (_isEditorData) return;
#endif
            StopAll();
            if (_dataGuid != null && _dataGuid.HasValue)
            {
                // 回收原始数据
                ConfigCache.Instance.Recycle<DataEntity>(_dataGuid.Value);
                _dataGuid = null;
            }
            if (_dataEntity != null)
            {
                UnionFactory.RecycleDataEntity(_dataEntity);
                _dataEntity = null;
            }
            if (_entity != null)
            {
                // 回收逻辑层
                _builder.Release(_entity);
                _entity = null;
            }
            FindTool.Recycle(_id);
        }

        private void Cancel()
        {
            if (_dataGuid == null && !_dataGuid.HasValue)
                return;
            ConfigCache.Instance.Recycle<DataEntity>(_dataGuid.Value);
            _dataGuid = null;
        }

        public void Unload()
        {
            if (_loadState == ConfigCacheLoadState.Init ||
                _loadState == ConfigCacheLoadState.Unload)
            {
                Log.Normal("Player already unloaded, skip. state=" + _loadState);
                return;
            }
            _loadState = ConfigCacheLoadState.Unload;
            Recycle();
        }

        public void ResetTime(string sMemberName) { if (_valid) _entity.ResetTime(sMemberName); }

        public void Play(string sMemberName) { if (_valid) _entity.Play(sMemberName); else Log.Warn("[Player] play member war: player initialized not completed!"); }

        public void Pause(string sMemberName) { if (_valid) _entity.Pause(sMemberName); }

        public void PauseAll() { if (_valid) _entity.PauseAll(); }

        public void Resume(string sMemberName) { if (_valid) _entity.Resume(sMemberName); }

        public void ResumeAll() { if (_valid) _entity.ResumeAll(); }

        public void Stop(string sMemberName) { if (_valid) _entity.Stop(sMemberName); }

        public void StopAll() { if (_entity != null) _entity.StopAll(); }

        public void GetRunInfo(StringBuilder sb)
        {
            if (_valid)
                _entity.GetRunInfo(sb);
        }

        private void BindEntity(DataEntity dataEntity)
        {
            if (!_builder.TryBuild(dataEntity, _target, out Entity entity, out ParseReport report))
            {
                _entity = null;
                _dataEntity = dataEntity;
                Log.Err($"[Player] BindEntity failed id={_id} name={_name} : {report.ToSummary()}");
                return;
            }
            _entity = entity;
            _dataEntity = dataEntity;
        }
    }
}