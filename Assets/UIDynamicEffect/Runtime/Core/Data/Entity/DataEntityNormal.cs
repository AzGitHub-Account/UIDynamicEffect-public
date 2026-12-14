using MessagePack;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Entity.Normal, typeof(DataEntity))]
    [MessagePackBindLogic(typeof(EntityNormal), typeof(Entity))]
#endif
    public partial class DataEntityNormal : DataEntity
    {
    }
}