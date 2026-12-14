using System.Collections.Generic;


namespace UIDynamicEffect.Runtime
{
    public partial class Entity : LiveBase, IEntity
    {
        private DataEntity _dataEntity;
        private string _name = string.Empty;
        private int _id = Const.INVALID_RUNTIME_ID;
        private readonly List<Member> _members = new List<Member>();
        private readonly Dictionary<string, Member> _dicMemberNames = new Dictionary<string, Member>();

        public sealed override void Update(float deltaTime)
        {
            foreach (Member member in _members)
                if (member.IsRunning)
                    member.Update(deltaTime);
            OnUpdate(deltaTime);
        }

        public bool IsClean
            => _members.Count == 0 && _dicMemberNames.Count == 0;

        public void Parse(DataEntity dataEntity, string name)
        {
            _dataEntity = dataEntity;
            _name = name;
        }

        public sealed override void Recycle()
        {
            _id = Const.INVALID_RUNTIME_ID;
            _name = string.Empty;
            _members.Clear();
            _dicMemberNames.Clear();
            _dataEntity = null;
            base.Recycle();
        }

        public void ResetTime(string memberName)
        {
            Member member = GetMember(memberName);
            if (member != null)
                member.Reset();
        }

        public void Play(string memberName)
        {
            Member member = GetMember(memberName);
            if (member != null)
                member.Play();
        }

        public void PauseAll()
        {
            foreach (var member in _members)
                if (member.IsRunning)
                    member.Pause();
        }

        public void Pause(string memberName)
        {
            Member member = GetMember(memberName);
            if (member != null)
                member.Pause();
        }

        public void ResumeAll()
        {
            foreach (var member in _members)
                if (member.IsPause)
                    member.Resume();
        }

        public void Resume(string memberName)
        {
            Member member = GetMember(memberName);
            if (member != null)
                member.Resume();
        }

        public void Stop(string memberName)
        {
            Member member = GetMember(memberName);
            if (member != null)
                member.Stop();
        }

        public void StopAll()
        {
            foreach (var m in _members)
                m.Stop();
        }

        public void SetId(int id)
        {
            _id = id;
        }

        public void GetRunInfo(System.Text.StringBuilder sb)
        {
            if (DefineConfig.DEBUG)
            {
                if (_dataEntity != null)
                {
                    sb.Append("\t");
                    sb.Append(_name);
                    sb.Append("\t ID:");
                    sb.AppendLine(_id.ToString());
                    foreach (var member in _members)
                    {
                        member.GetRunInfo(sb);
                    }
                }
            }
        }

        private Member GetMember(string memberName)
        {
            if (string.IsNullOrEmpty(memberName))
                return null;
            _dicMemberNames.TryGetValue(memberName, out Member member);
            return member;
        }
    }
}