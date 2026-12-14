using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public interface IComponent
    {
        void Parse(Transform child, DataComponent dataComponent);
        /// <summary>
        /// Component自身不携带时间,这里只做转发
        /// </summary>
        void ResetTime();
        void NotifyTime(float time);
    }
}