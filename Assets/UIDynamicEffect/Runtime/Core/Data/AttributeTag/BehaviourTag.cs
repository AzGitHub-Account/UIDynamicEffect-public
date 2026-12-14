/// 编辑模式下自动化使用,不进运行时
#if UNITY_EDITOR
using System;


namespace UIDynamicEffect.Runtime
{
    public class PopupAttribute : Attribute
    {
        public string Name;
        public PopupAttribute(string name)
        {
            Name = name;
        }
    }

    public class BehaviourPopupAttribute : PopupAttribute
    {
        public BehaviourPopupAttribute(string name) : base(name) { }
    }
}
#endif