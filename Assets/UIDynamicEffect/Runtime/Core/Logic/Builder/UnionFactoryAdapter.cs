using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    // 当前由Manager构造, 共享给Player.
    // 内部实现需无状态，可安全共享
    public sealed class UnionFactoryAdapter : ILogicFactory
    {
        public bool TryCreateEntity(DataEntity data, out Entity entity)
        {
            entity = UnionFactory.GetEntity(data);
            return entity != null;
        }

        public bool TryCreateMember(DataMember data, out Member member)
        {
            member = UnionFactory.GetMember(data);
            return member != null;
        }

        public bool TryCreateComponent(DataComponent data, out Component component)
        {
            component = UnionFactory.GetComponent(data);
            return component != null;
        }

        public bool TryCreateBehaviour(DataBehaviour data, out Behaviour behaviour)
        {
            behaviour = UnionFactory.GetBehaviour(data);
            return behaviour != null;
        }

        public bool IsRegistered(IData data) => UnionFactory.IsRegistered(data);

        public void RecycleEntity(Entity entity) => UnionFactory.RecycleEntity(entity);
        public void RecycleMember(Member member) => UnionFactory.RecycleMember(member);
        public void RecycleComponent(Component component) => UnionFactory.RecycleComponent(component);
        public void RecycleBehaviour(Behaviour behaviour) => UnionFactory.RecycleBehaviour(behaviour);
    }

    // 当前由Manager构造, 共享给Player.
    // 内部实现需无状态，可安全共享
    public sealed class FindToolTransformResolver : ITransformResolver
    {
        public Transform Resolve(int rootId, string path) => FindTool.Find(rootId, path);
    }
}