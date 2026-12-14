// RegistryIds.cs + LanguageAttributeTag.cs


namespace UIDynamicEffect.Runtime
{
    public static class RegistryId
    {
        // 无效          -1
        // Entity       0 - 999
        // Member       1000 - 1999
        // Component    2000 - 2999
        // Behaviour    3000 - 3999

        public static class _Entity
        {
            // Entity   0 - 999
            public const int Base = 100;
            public const int Normal = 101;
        }

        public static class _Member
        {
            // Member   1000 - 1999
            public const int Base = 1000;
            public const int Normal = 1001;
        }

        public static class _Component
        {
            // Component    2000 - 2999
            public const int Base = 2000;
            public const int Normal = 2001;
        }

        public static class _Behaviour
        {
            // Behaviour    3000 - 3999
            public const int Base = 3000;
            public const int Position = 3002;               // 移动
            public const int Scale = 3003;                  // 缩放
            public const int Alpha = 3004;                  // Graphic.color.a
            public const int Color = 3005;                  // Graphic.color
            public const int Active = 3006;                 // Active
            public const int MemberTrigger = 3007;             // 播放成员
            public const int TextInit = 3008;               // 初始化TMPro.Text文本内容
            public const int TextWriter = 3009;             // 打字机
        }
    }
}