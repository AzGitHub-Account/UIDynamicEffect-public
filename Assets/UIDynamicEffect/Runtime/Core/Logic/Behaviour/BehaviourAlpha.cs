using UnityEngine;
using UnityEngine.UI;


namespace UIDynamicEffect.Runtime
{
    public class BehaviourAlpha : TweenBehaviour<DataBehaviourAlpha>
    {
        private Graphic _graphic;

        protected override bool _isValidTarget => _graphic != null;

        protected override void OnParseTyped(Transform transform, DataBehaviourAlpha data)
        {
            _graphic = transform.GetComponent<Graphic>();
        }

        protected override void OnProgress(float normalized)
        {
            Color color = _graphic.color;
            color.a = LerpUtils.LerpFloat(Data.From, Data.To, normalized);
            _graphic.color = color;
        }

        protected override void OnRelease() => _graphic = null;
    }
}