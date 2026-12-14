// RegistryIds.cs + LanguageAttributeTag.cs


#if UNITY_EDITOR
namespace UIDynamicEffect.Runtime
{
    /// <summary>
    /// 数据层
    /// </summary>
    public static class LanguageAttributeTag
    {
        public static class _Member { }
        public static class _Component { }
        public static class _Behaviour
        {
            public const string Active = "显隐";
            public const string Alpha = "透明度";
            public const string Color = "颜色";
            public const string MemberTrigger = "成员播放";
            public const string Position = "位置";
            public const string Scale = "缩放";
            public const string TextInit = "初始化文本";
            public const string TextWriter = "打字机";
        }
    }
}
#endif