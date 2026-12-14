using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public class BehaviourPosition : TweenBehaviour<DataBehaviourPosition>
    {
        private RectTransform _rectTransform;

        protected override bool _isValidTarget => _rectTransform != null;

        protected override void OnParseTyped(Transform transform, DataBehaviourPosition dataBehaviourPosition)
        {
            _rectTransform = transform.GetComponent<RectTransform>();
        }

        protected override void OnProgress(float normalized)
        {
            _rectTransform.anchoredPosition = LerpUtils.LerpVector3(Data.From, Data.To, normalized);
        }

        protected override void OnRelease() => _rectTransform = null;
    }
}