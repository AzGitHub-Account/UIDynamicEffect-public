using System.Collections.Generic;

namespace UIDynamicEffect.Runtime
{
    public enum MemberRunState { None = 0, Init = 1, Play = 2, Pause = 3, Stop = 4, }

    /// <summary>
    /// 成员逻辑, 播放时以成员为单位控制
    /// </summary>
    public partial class Member : LiveBase, IMember
    {
        public bool IsPause => _memberRunState == MemberRunState.Pause;
        public bool IsRunning => _memberRunState == MemberRunState.Play;
        public string Name => _dataMember != null ? _dataMember.Name : string.Empty;

        /// <summary>
        /// 最后一次播放的时间点
        /// </summary>
        private float _lastTime = 0f;
        private DataMember _dataMember;
        private MemberRunState _memberRunState = MemberRunState.None;
        private readonly List<Component> _components = new List<Component>();

        public sealed override void Recycle()
        {
            _components.Clear();
            _memberRunState = MemberRunState.None;
            _dataMember = null;
            base.Recycle();
        }

        public bool IsClean => _components.Count == 0;

        public void Parse(DataMember dataMember)
        {
            _dataMember = dataMember;
            _memberRunState = MemberRunState.Init;
            _lastTime = 0f;
        }

        public void Reset()
        {
            if (_memberRunState != MemberRunState.None)
            {
                if (_memberRunState != MemberRunState.Init)
                {
                    _memberRunState = MemberRunState.Init;
                    _lastTime = 0f;
                    foreach (Component component in _components)
                        component.ResetTime();
                }
            }
            else
                Log.Err("Member init failed!");
        }

        public void NotifyTime(float time)
        {
            if (_memberRunState == MemberRunState.Play ||
                _memberRunState == MemberRunState.Pause)
            {
                foreach (Component component in _components)
                    component.NotifyTime(time);
            }
        }

        public void Play()
        {
            if (_memberRunState != MemberRunState.None)
                Replay();
        }

        public void Replay()
        {
            _lastTime = 0f;
            Reset();
            if (_memberRunState != MemberRunState.None &&
                _memberRunState != MemberRunState.Play)
            { _memberRunState = MemberRunState.Play; }
        }

        public void Pause()
        {
            if (_memberRunState == MemberRunState.Play)
                _memberRunState = MemberRunState.Pause;
        }

        public void Resume()
        {
            if (_memberRunState == MemberRunState.Pause)
                _memberRunState = MemberRunState.Play;
        }

        public void Stop()
        {
            if (_memberRunState != MemberRunState.None &&
                _memberRunState != MemberRunState.Stop)
            {
                _lastTime = 0f;
                _memberRunState = MemberRunState.Stop;
            }
        }

        public void GetRunInfo(System.Text.StringBuilder sb)
        {
            if (DefineConfig.DEBUG)
            {
                if (IsRunning) sb.Append("<color=#00ff00>");
                sb.Append("\t\tname=");
                sb.Append(Name);
                sb.Append(",\tRunState=");
                sb.Append(_memberRunState);
                sb.Append(",\ttime=");
                sb.Append(_lastTime.ToString());
                sb.AppendLine(IsRunning ? "</color>" : "");
            }
        }
    }
}