using MessagePack;
using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Behaviour.Scale, typeof(DataBehaviour))]
    [MessagePackBindLogic(typeof(BehaviourScale), typeof(Behaviour))]
    [BehaviourPopup(LanguageAttributeTag._Behaviour.Scale)]
#endif
    [System.Serializable]
    public partial class DataBehaviourScale : DataBehaviour
    {
        [SerializeField][Key(100)] public Vector3 From = Vector3.zero;
        [SerializeField][Key(101)] public Vector3 To = Vector3.zero;

        protected override void OnRecycle()
        {
            From = Vector3.zero;
            To = Vector3.zero;
        }
    }
}