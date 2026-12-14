using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public partial class Behaviour
    {
        // currTime: 当前成员(Member)播放时间点
        public sealed override void Update(float currTime)
        {
            if (_dataBehaviour == null) return;

            float lastTime = _lastTime;
            // 行为进度与成员进度相同, 即使非活跃状态此值也要覆写
            _lastTime = currTime;

            // 统一用小、大时间点来定义
            float left = Mathf.Min(lastTime, currTime);         // 更早的时间点
            float right = Mathf.Max(lastTime, currTime);        // 晚

            // 快检
            if (!IsActiveAtTime(left, right)) return;

            float duration = _dataBehaviour.Duration;

            // 快检通过, 行为节点处于活跃状态
            //      接下来只专注行为节点内运行的时间点 [EnterTime, ExitTime] 部分, 无需考虑 [0, EnterTime) 部分


            // 对齐到行为节点内时间
            float offsetLeft = left - _dataBehaviour.EnterTime;
            float offsetRight = right - _dataBehaviour.EnterTime;

            float offset;
            LiveState liveState;
            if (duration > 0)
                switch (_loopMode)
                {
                    case LoopMode.Pingpong:
                        liveState = QueryPingpongOffset(offsetLeft, offsetRight, duration, out offset);
                        break;
                    case LoopMode.Loop:
                        liveState = QueryLoopOffset(offsetLeft, offsetRight, duration, out offset);
                        break;
                    case LoopMode.None:
                    case LoopMode.Passive:
                        liveState = QueryDefaultOffset(offsetLeft, offsetRight, duration, out offset);
                        break;
                    default:
                        offset = 0;
                        liveState = LiveState.None;
                        Log.Err($"[Behaviour.Update] : 未识别的 LoopMode: {_loopMode}");
                        break;
                }
            else
            {
                // 注意: 时长小于0时仅执行 Enter();
                offset = 0f;
                liveState = LiveState.Enter;
            }

            switch (liveState)
            {
                case LiveState.Enter:
                    Enter();
                    break;
                case LiveState.Exit:
                    Exit();
                    break;
                case LiveState.ReEnter:
                    // 这里重入触发一次Exit，表现会在当帧被Enter覆盖掉
                    // 用于 单向Loop 跨循环次数时处理
                    Exit();
                    Enter();
                    break;
                case LiveState.None:
                case LiveState.Update:
                    DefaultUpdate(offset);
                    break;
                default:
                    Log.Err($"未识别的生命周期: {liveState}");
                    break;
            }
        }

        /// <summary>
        /// 行为节点活跃状态快检
        /// </summary>
        protected sealed override bool IsActiveAtTime(float lastTime, float currTime)
        {
            if (!_isValidData) { return false; }

            // 当前帧未进入区间: false
            if (currTime < _dataBehaviour.EnterTime) { return false; }      // 当前帧未开始

            // 非循环 上一帧未结束: true / 上一帧已结束: false
            LoopMode loopMode = _loopMode;
            if (loopMode == LoopMode.None || loopMode == LoopMode.Passive)
                return lastTime <= _dataBehaviour.ExitTime;                 // 上一帧是否已结束

            // 正在播放: true
            return true;
        }

        /// <summary>
        /// 尝试曲线采样
        /// </summary>
        /// <param name="localTime">行为节点内运行时长 [0, Duration]</param>
        /// <returns></returns>
        protected virtual float EvaluateRate(float localTime)
        {
            if (!_isValidData) return 0f;
            if (_dataBehaviour.Duration <= 0) return 0f;
            float rate = Mathf.Clamp01(localTime / _dataBehaviour.Duration);
            if (_curve != null) return _curve.Evaluate(rate);
            return rate;
        }

        /// <summary>Pingpong</summary>
        private LiveState QueryPingpongOffset(float offsetLeft, float offsetRight, float duration, out float offset)
        {
            // 上一帧是否正向播放
            bool lastIsForward = IsForward(offsetLeft, duration);
            // 当帧是否正向播放
            bool currIsForward = IsForward(offsetRight, duration);

            if (lastIsForward != currIsForward)
            {
                // 上一帧为正向播放, 触发回弹 (Duration -> 0)
                if (lastIsForward)
                {
                    offset = duration;
                    return LiveState.Exit;
                }
                // 上一帧为反向播放, 触发 (0 -> Duration)
                else
                {
                    offset = 0f;
                    return LiveState.Enter;
                }
            }

            offset = offsetRight;
            return LiveState.Update;
        }

        /// <summary>Loop</summary>
        private LiveState QueryLoopOffset(float offsetLeft, float offsetRight, float duration, out float offset)
        {
            float speed = 1 / duration;
            int stepLeft = Mathf.CeilToInt(offsetLeft * speed);
            int stepRight = Mathf.CeilToInt(offsetRight * speed);
            // 跨循环情况下
            if (stepRight > stepLeft)
            {
                offset = 0f;
                return offsetLeft >= 0 ? LiveState.ReEnter : LiveState.Enter;
            }

            offset = offsetRight;
            return LiveState.Update;
        }

        private LiveState QueryDefaultOffset(float offsetLeft, float offsetRight, float duration, out float offset)
        {
            if (offsetLeft <= 0 && offsetRight >= 0)
            {
                offset = 0f;
                return LiveState.Enter;
            }
            else if (offsetLeft <= duration && offsetRight >= duration)
            {
                offset = duration;
                return LiveState.Exit;
            }

            offset = offsetRight;
            return LiveState.Update;
        }

        private void DefaultUpdate(float offset)
        {
            float normalized = TimeUtils.GetLoopTime(offset, _dataBehaviour.Duration, _loopMode);
            // 缓动曲线取值
            float rate = EvaluateRate(normalized);
            OnUpdate(rate);
        }

        private bool IsForward(float time, float duration)
        {
            if (duration <= 0 || _loopMode != LoopMode.Pingpong)
                return true;
            if (time < 0)
                return false;
            return TimeUtils.IsForward(time, _dataBehaviour.Duration);
        }
    }
}