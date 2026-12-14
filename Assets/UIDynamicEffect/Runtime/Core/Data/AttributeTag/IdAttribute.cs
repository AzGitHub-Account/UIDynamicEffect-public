/// 编辑模式下自动化使用，不进运行时
#if UNITY_EDITOR
using System;


namespace UIDynamicEffect.Runtime
{
    // 为了标记子类ID
    /// <summary>
    /// 注意：此标记为编辑模式下工作标签 被 #if UNITY_EDITOR 包裹, 调用方也需要包裹
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
    public class MessagePackIdAttribute : Attribute
    {
        public int Id;
        public Type Parent;

        /// <summary>
        /// 标记子类
        /// </summary>
        /// <param name="id">ID: 类的ID</param>
        /// <param name="parent">parent: 父类</param>
        public MessagePackIdAttribute(int id, Type parent = null)
        {
            this.Id = id;
            this.Parent = parent;
        }
    }

    // 标记绑定的逻辑类
    /// <summary>
    /// 注意：此标记为编辑模式下工作标签 被 #if UNITY_EDITOR 包裹, 调用方也需要包裹
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class MessagePackBindLogicAttribute : Attribute
    {
        public Type Bind;
        public Type Base;
        public MessagePackBindLogicAttribute(Type Bind, Type Base = null)
        {
            this.Bind = Bind;
            this.Base = Base;
        }
    }
}
#endif