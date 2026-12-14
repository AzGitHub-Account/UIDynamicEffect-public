using UnityEngine;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public class MemberItemInfo : IScrollViewItemInfo
    {
        private DataMember _dataMember;

        public override string Title
        {
            get { return _dataMember != null ? _dataMember.Name : "Empty"; }
            set
            {
                if (_dataMember != null)
                {
                    _dataMember.Name = value;
                    base.Title = value;
                }
            }
        }

        public MemberItemInfo(DataMember dataMember)
        {
            _dataMember = dataMember;
            CollectInfo();
        }

        public bool Equals(DataMember dataMember)
        {
            return dataMember == _dataMember;
        }

        public void CollectInfo()
        {
            if (_dataMember == null) return;

            float t = 0f;
            bool loopPassive = false;
            foreach (var dataComponent in _dataMember.DataComponents)
            {
                foreach (var dataBehaviour in dataComponent.DataBehaviours)
                {
                    var normal = dataBehaviour;
                    if (normal != null)
                    {
                        t = Mathf.Max(t, normal.ExitTime);
                        if (!loopPassive && normal.Loop != LoopMode.None)
                            loopPassive = true;
                    }
                    else
                        Log.Err("Empty!");
                }
            }
            LoopMode memberLoop = _dataMember.Loop;
            if (memberLoop == LoopMode.None || memberLoop == LoopMode.Passive)
                _dataMember.Loop = loopPassive ? LoopMode.Passive : LoopMode.None;

            _dataMember.Time = t;
        }
    }
}