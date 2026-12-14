using System;
using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public partial class Behaviour : LiveBase, IBehaviour
    {
        protected DataBehaviour _dataBehaviour;
        protected Transform _transform;

        /// <summary>
        /// 数据是否有效
        /// </summary>
        protected virtual bool _isValidData => _dataBehaviour != null;
        /// <summary>
        /// 目标节点是否有效
        /// 空节点默认无效
        /// </summary>
        protected virtual bool _isValidTarget => _transform != null;
        /// <summary>
        /// 当前节点是否有效
        /// </summary>
        protected virtual bool _isValid => _isValidData && _isValidTarget;
        protected virtual LoopMode _loopMode => _isValidData ? _dataBehaviour.Loop : LoopMode.None;

        /// <summary>
        /// 最近一次运行的时刻
        /// </summary>
        private float _lastTime = -1f;
        private DataCurve _curveConfig;
        /// <summary>
        /// 曲线标识, 用于回收曲线, 可空
        /// </summary>
        private Guid? _curveGuid = null;
        private string _curveName = string.Empty;
        private AnimationCurve _curve;

        #region virtual
        /// <summary>
        /// 解析数据，派发到子类
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="dataBehaviour"></param>
        public virtual void Parse(Transform transform, DataBehaviour dataBehaviour)
        {
            _transform = transform;
            _dataBehaviour = dataBehaviour;
            _curveName = _dataBehaviour?.CurveName;
            if (!string.IsNullOrEmpty(_curveName))
                _curveGuid = ConfigCache.Instance.LoadAsync<DataCurve>(
                    _dataBehaviour.CurveName,
                    CacheType.Curve,
                    OnCurveLoaded);

            OnParse(transform, _dataBehaviour);
        }

        /// <summary>
        /// 仅特定节点类型需根 Id
        /// </summary>
        /// <param name="rootId"></param>
        public virtual void SetRootId(int rootId) { }

        protected virtual void OnParse(Transform transform, DataBehaviour dataBehaviour) { }
        protected virtual void OnSetValue(float normalized) { }
        #endregion

        public void ResetTime()
        {
            _lastTime = -1f;
        }

        public void NotifyTime(float time)
        {
            _lastTime = time;
        }

        #region override
        public sealed override void Recycle()
        {
            if (_curveGuid.HasValue)
            {
                ConfigCache.Instance.Recycle<DataCurve>(_curveGuid.Value);
                _curveGuid = null;
                _curveConfig = null;
            }
            _curve = null;
            _curveName = string.Empty;
            _lastTime = -1f;
            _dataBehaviour = null;
            _transform = null;
            base.Recycle();
        }

        public sealed override void Enter()
        {
            if (!_isValid) return;
            base.Enter();
        }

        public sealed override void Exit()
        {
            if (!_isValid) return;
            base.Exit();
        }

        protected override void OnEnter() { SetValue(EvaluateRate(0f)); }
        protected override void OnUpdate(float normalized) { SetValue(normalized); }
        protected override void OnExit() { SetValue(EvaluateRate(_dataBehaviour.Duration)); }
        #endregion

        protected void SetValue(float normalized)
        {
            if (!_isValid) { return; }
            OnSetValue(normalized);
        }

        private void OnCurveLoaded(DataCurve curveConfig)
        {
            if (_curveGuid.HasValue)
            {
                _curveConfig = curveConfig;
                _curve = _curveConfig.Get();
            }
            else
            {
                _curve = null;
                Log.Warn("[Behaviour] Curve loaded! but callback invalid! " +
                    "guid={\"empty\"}," +
                    $"data={_dataBehaviour != null}, curve name={_curveName}");
            }
#if UNITY_EDITOR
            if (curveConfig == null)
            {
                // TODO: 后续需要添加反查能力
                bool isEmptyData = _dataBehaviour == null;
                string template = "[Behaviour] Load curve failed! " +
                    "{0}  " +
                    "EnterTime:{1}s " +
                    "ExitTime:{2}s ";
                Log.Err(string.Format(template,
                    isEmptyData ? "" : _dataBehaviour.ToString(),
                    isEmptyData ? 0 : _dataBehaviour.EnterTime, isEmptyData ?
                    0 :
                    _dataBehaviour.ExitTime));
            }
#endif
        }
    }
}