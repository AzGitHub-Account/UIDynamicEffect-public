using MessagePack;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Behaviour.Active, typeof(DataBehaviour))]
    [MessagePackBindLogic(typeof(BehaviourActive), typeof(Behaviour))]
    [BehaviourPopup(LanguageAttributeTag._Behaviour.Active)]
#endif
    [System.Serializable]
    public partial class DataBehaviourActive : DataBehaviour
    {
        [Key(100)] public bool Active = false;

        protected override void OnRecycle()
        {
            Active = false;
        }
    }
}