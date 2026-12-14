using UnityEngine;
using UnityEngine.UI;


namespace UIDynamicEffect.Runtime
{
    public class BehaviourColor : TweenBehaviour<DataBehaviourColor>
    {
        private Graphic _graphic;

        protected override bool _isValidTarget => _graphic != null;

        protected override void OnParseTyped(Transform transform, DataBehaviourColor dataBehaviour)
        {
            _graphic = transform.GetComponent<Graphic>();
        }

        protected override void OnProgress(float normalized)
        {
            Color color = LerpUtils.LerpColor(Data.From, Data.To, normalized);
            _graphic.color = color;
        }

        protected override void OnRelease() => _graphic = null;
    }
}