


namespace UIDynamicEffect.Runtime
{
    public partial class Member
    {
        public sealed override void Update(float deltaTime)
        {
            if (!IsRunning) { return; }

            float lastTime = _lastTime;
            float currTime = lastTime + deltaTime;
            if (!IsActiveAtTime(lastTime, currTime))
            {
                Stop();     // 停止播放
                return;
            }

            // 成员为外部最小播放单位，非活跃状态下时长不推进
            _lastTime = currTime;

            float duration = _dataMember.Time;
            LoopMode loopMode = _dataMember.Loop;
            // 控制整个成员的播放时间点
            float playTime = GetLoopTime(currTime, duration, loopMode);
            switch (loopMode)
            {
                case LoopMode.Loop:
                    {
                        if (GetLoopTime(lastTime, duration, loopMode) > playTime)
                        {
                            playTime = 0f;
                            NotifyTime(0f);
                        }
                        break;
                    }
                case LoopMode.Pingpong:
                    {
                        bool lastIsForward = TimeUtils.IsForward(lastTime, duration);
                        bool currIsForward = TimeUtils.IsForward(currTime, duration);
                        if (lastIsForward != currIsForward)
                        {
                            if (lastIsForward)
                            {
                                playTime = duration;
                                NotifyTime(duration);
                            }
                            else
                            {
                                playTime = 0f;
                                NotifyTime(0f);
                            }
                        }
                        break;
                    }
                case LoopMode.Passive:
                    // 被动循环不进行处理
                    break;
                case LoopMode.None:
                    {
                        // 非循环模式下需要对齐到max
                        if (currTime > duration)
                            playTime = duration;
                        break;
                    }
                default:
                    {
                        Log.Err($"[Member] : LoopMode 未识别: {loopMode}");
                        break;
                    }
            }

            foreach (Component component in _components)
                component.Update(playTime);

            OnUpdate(playTime);
        }

        protected override bool IsActiveAtTime(float lastTime, float currTime)
        {
            if (_dataMember == null) { return false; }

            if (_dataMember.Loop == LoopMode.None)
            {
                float duration = _dataMember.Time;
                return (lastTime < duration && currTime >= duration) ||
                    currTime < duration;
            }
            return true;
        }

        private float GetLoopTime(float time, float duration, LoopMode loopMode)
        {
            return TimeUtils.GetLoopTime(time, duration, loopMode);
        }
    }
}