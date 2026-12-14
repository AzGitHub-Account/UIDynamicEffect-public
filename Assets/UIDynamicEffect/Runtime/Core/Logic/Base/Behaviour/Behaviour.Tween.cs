


namespace UIDynamicEffect.Runtime
{
    /// <summary>
    /// 随进度做缓动动画的行为基类
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public abstract class TweenBehaviour<TData> : Behaviour<TData> where TData : DataBehaviour
    {
        protected sealed override void OnSetValue(float normalized) => OnProgress(normalized);

        /// <summary>
        /// 更新进度。
        /// [param normalized 已采样的值 from(0) -> to(1)
        /// 注意: 可能小于 0 或大于 1,取决于曲线采样结果]
        /// </summary>
        /// <param name="normalized">权重, 经曲线采样后(如果配置了曲线)的结果</param>
        protected abstract void OnProgress(float normalized);
    }
}