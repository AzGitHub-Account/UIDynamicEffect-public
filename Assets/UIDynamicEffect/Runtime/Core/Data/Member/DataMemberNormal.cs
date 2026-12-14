using MessagePack;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Member.Normal, typeof(DataMember))]
    [MessagePackBindLogic(typeof(MemberNormal), typeof(Member))]
#endif
    public partial class DataMemberNormal : DataMember
    {

    }
}