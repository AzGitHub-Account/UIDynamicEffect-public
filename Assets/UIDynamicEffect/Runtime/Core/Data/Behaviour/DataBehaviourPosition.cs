using MessagePack;
using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Behaviour.Position, typeof(DataBehaviour))]
    [MessagePackBindLogic(typeof(BehaviourPosition), typeof(Behaviour))]
    [BehaviourPopup(LanguageAttributeTag._Behaviour.Position)]
#endif
    [System.Serializable]
    public partial class DataBehaviourPosition : DataBehaviour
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