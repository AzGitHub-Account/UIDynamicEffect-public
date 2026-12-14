using MessagePack;



namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Component.Normal, typeof(DataComponent))]
    [MessagePackBindLogic(typeof(ComponentNormal), typeof(Component))]
#endif
    public partial class DataComponentNormal : DataComponent
    {
    }
}