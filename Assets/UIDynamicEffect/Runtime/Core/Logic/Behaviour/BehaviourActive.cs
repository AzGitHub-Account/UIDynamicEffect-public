using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public class BehaviourActive : InstantBehaviour<DataBehaviourActive>
    {
        private GameObject _target;

        protected override bool _isValidTarget => _target != null;

        protected override void OnParseTyped(Transform transform, DataBehaviourActive data)
        {
            _target = transform.gameObject;
        }

        protected override void OnEnter()
        {
            if (_target.activeSelf == Data.Active) { return; }
            _target.SetActive(Data.Active);
        }

        protected override void OnRelease() => _target = null;
    }
}