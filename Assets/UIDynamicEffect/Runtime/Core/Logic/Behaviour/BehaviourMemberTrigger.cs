using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public class BehaviourMemberTrigger : InstantBehaviour<DataBehaviourPlayMember>
    {
        private int _rootId = Const.INVALID_RUNTIME_ID;

        protected override bool _isValidData =>
            base._isValidData && _rootId != Const.INVALID_RUNTIME_ID && !string.IsNullOrEmpty(Data.MemberName);

        public override void SetRootId(int rootId) => _rootId = rootId;

        protected override void OnParseTyped(Transform transform, DataBehaviourPlayMember data) { }

        protected override void OnEnter()
        {
            Manager.Instance.Play(_rootId, Data.MemberName);
        }

        protected override void OnExit()
        {
            if (_rootId == Const.INVALID_RUNTIME_ID) { return; }
            Manager.Instance.Stop(_rootId, Data.MemberName);
        }

        protected override void OnRelease() => _rootId = Const.INVALID_RUNTIME_ID;
    }
}