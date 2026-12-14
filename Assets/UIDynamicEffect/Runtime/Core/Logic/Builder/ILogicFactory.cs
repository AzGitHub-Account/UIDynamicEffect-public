


namespace UIDynamicEffect.Runtime
{
    public interface ILogicFactory
    {
        bool TryCreateEntity(DataEntity data, out Entity entity);
        bool TryCreateMember(DataMember data, out Member member);
        bool TryCreateComponent(DataComponent data, out Component component);
        bool TryCreateBehaviour(DataBehaviour data, out Behaviour behaviour);

        bool IsRegistered(IData data);

        void RecycleEntity(Entity entity);
        void RecycleMember(Member member);
        void RecycleComponent(Component component);
        void RecycleBehaviour(Behaviour behaviour);
    }
}