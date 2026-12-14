using System.Collections.Generic;
using UnityEngine;

namespace UIDynamicEffect.Runtime
{
    public partial class Component : LiveBase, IComponent
    {
        private DataComponent _dataComponent;
        private readonly List<Behaviour> _behaviours = new List<Behaviour>();

        public bool IsClean => _behaviours.Count == 0;

        public void Parse(Transform child, DataComponent dataComponent)
        {
            _dataComponent = dataComponent;

            OnParse(child, _dataComponent);
        }

        public sealed override void Recycle()
        {
            _behaviours.Clear();
            _dataComponent = null;
            base.Recycle();
        }

        public sealed override void Update(float playTime)
        {
            foreach (Behaviour behaviour in _behaviours)
                behaviour.Update(playTime);
            base.Update(playTime);
        }

        public void ResetTime()
        {
            foreach (Behaviour b in _behaviours)
                b.ResetTime();
        }

        public void NotifyTime(float time)
        {
            foreach (Behaviour behaviour in _behaviours)
                behaviour.NotifyTime(time);
        }

        protected virtual void OnParse(Transform child, DataComponent dataComponent) { }
    }
}