


namespace UIDynamicEffect.Runtime
{
    /// <summary>
    /// 瞬时行为基类, 不参与补间, 仅生效 Enter/Exit
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public abstract class InstantBehaviour<TData> : Behaviour<TData> where TData : DataBehaviour
    {
        protected sealed override void OnSetValue(float normalized) { }
        protected sealed override void OnUpdate(float normalized) { }
    }
}