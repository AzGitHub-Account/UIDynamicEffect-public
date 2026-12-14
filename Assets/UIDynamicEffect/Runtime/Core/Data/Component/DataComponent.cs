using System.Collections.Generic;
using MessagePack;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Component.Base, null)]
    [MessagePackBindLogic(typeof(Component))]
#endif
    public abstract partial class DataComponent : IComponentData
    {
        [Key(1)] public string Path = string.Empty;
        [Key(0)] public List<DataBehaviour> DataBehaviours = new List<DataBehaviour>();

        public void Recycle()
        {
            foreach (var dataBehaviour in DataBehaviours)
                UnionFactory.RecycleDataBehaviour(dataBehaviour);
            DataBehaviours.Clear();
            Path = string.Empty;
            OnRecycle();
        }

        protected virtual void OnRecycle() { }
    }
}