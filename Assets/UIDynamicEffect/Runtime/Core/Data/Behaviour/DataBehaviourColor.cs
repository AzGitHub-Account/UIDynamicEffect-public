using MessagePack;
using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Behaviour.Color, typeof(DataBehaviour))]
    [MessagePackBindLogic(typeof(BehaviourColor), typeof(Behaviour))]
    [BehaviourPopup(LanguageAttributeTag._Behaviour.Color)]
#endif
    [System.Serializable]
    public partial class DataBehaviourColor : DataBehaviour
    {
        [SerializeField][Key(101)] public Color From = Color.white;
        [SerializeField][Key(102)] public Color To = Color.white;

        protected override void OnRecycle()
        {
            From = Color.white;
            To = Color.white;
        }
    }
}