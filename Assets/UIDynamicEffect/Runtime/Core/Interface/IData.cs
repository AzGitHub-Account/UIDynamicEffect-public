


namespace UIDynamicEffect.Runtime
{
    public interface IData : IPoolElement
    {
        /// <summary>
        /// 拷贝数据, 深拷贝
        /// </summary>
        /// <param name="source"></param>
        void Clone(IData source);
    }
}