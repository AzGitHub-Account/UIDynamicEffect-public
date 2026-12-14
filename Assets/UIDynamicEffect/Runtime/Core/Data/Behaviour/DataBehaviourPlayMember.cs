using MessagePack;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Behaviour.MemberTrigger, typeof(DataBehaviour))]
    [MessagePackBindLogic(typeof(BehaviourMemberTrigger), typeof(Behaviour))]
    [BehaviourPopup(LanguageAttributeTag._Behaviour.MemberTrigger)]
#endif
    [System.Serializable]
    public partial class DataBehaviourPlayMember : DataBehaviour
    {
        [Key(100)] public string MemberName = string.Empty;

        protected override void OnRecycle()
        {
            MemberName = string.Empty;
        }
    }
}