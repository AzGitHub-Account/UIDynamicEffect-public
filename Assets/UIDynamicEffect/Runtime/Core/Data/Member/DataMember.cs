using System.Collections.Generic;
using MessagePack;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Member.Base, null)]
    [MessagePackBindLogic(typeof(Member))]
#endif
    public abstract partial class DataMember : IMemberData
    {
        [Key(0)] public List<DataComponent> DataComponents = new List<DataComponent>();
        [Key(1)] public string Name = string.Empty;
        [Key(2)] public float Time = 0f;
        [Key(3)] public LoopMode Loop = LoopMode.None;

        public void Recycle()
        {
            foreach (var dataComponent in DataComponents)
                UnionFactory.RecycleDataComponent(dataComponent);
            DataComponents.Clear();
            Name = string.Empty;
            Time = 0f;
            Loop = LoopMode.None;
            OnRecycle();
        }

        protected virtual void OnRecycle() { }
    }
}