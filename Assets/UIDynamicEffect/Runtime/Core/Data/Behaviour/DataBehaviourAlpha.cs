using MessagePack;
using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Behaviour.Alpha, typeof(DataBehaviour))]
    [MessagePackBindLogic(typeof(BehaviourAlpha), typeof(Behaviour))]
    [BehaviourPopup(LanguageAttributeTag._Behaviour.Alpha)]
#endif
    [System.Serializable]
    public partial class DataBehaviourAlpha : DataBehaviour
    {
        [Min(0)][Key(100)] public float From;
        [Min(0)][Key(101)] public float To;

        protected override void OnRecycle()
        {
            From = 0f;
            To = 0f;
        }
    }
}