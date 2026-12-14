using System.Collections.Generic;
using MessagePack;


namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
#if UNITY_EDITOR
    [MessagePackId(RegistryId._Entity.Base, null)]
    [MessagePackBindLogic(typeof(Entity), null)]
#endif
    public abstract partial class DataEntity : IEntityData
    {
        [Key(0)]
        public List<DataMember> DataMembers = new List<DataMember>();

        public void Recycle()
        {
            foreach (var dataMember in DataMembers)
                UnionFactory.RecycleDataMember(dataMember);
            DataMembers.Clear();
            OnRecycle();
        }

        protected virtual void OnRecycle() { }
    }
}