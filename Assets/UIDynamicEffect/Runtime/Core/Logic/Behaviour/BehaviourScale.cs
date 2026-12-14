using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public class BehaviourScale : TweenBehaviour<DataBehaviourScale>
    {
        protected override void OnParseTyped(Transform transform, DataBehaviourScale data) { }

        protected override void OnProgress(float normalized)
        {
            _transform.localScale = LerpUtils.LerpVector3(Data.From, Data.To, normalized);
        }
    }
}