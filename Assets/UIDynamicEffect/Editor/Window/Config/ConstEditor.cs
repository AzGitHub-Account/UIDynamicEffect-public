using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public static class ConstEditor
    {
        public static class Path
        {
            public const string PATH_UNION_CONFIG = ConstPath.PATH_ROOT + "Runtime/Core/Union/UnionConfig.cs";

            public const string PATH_PREFAB_ROOT = ConstPath.PATH_UI_ROOT;
            public const string PATH_UIROOT = PATH_PREFAB_ROOT + "Root.prefab";

            public const string PATH_ROOT = ConstPath.PATH_ROOT;

            public const string PATH_BEHAVIOUR_TAG_PATH = PATH_ROOT + "Editor/Generator/BehaviourPopup.cs";

            /// <summary>
            /// 文件生成目录
            /// </summary>
            public const string PATH_BEHAVIOUR = PATH_ROOT + "Runtime/Core/Logic/Behaviour/{0}.cs";
            public const string PATH_DATA_BEHAVIOUR = PATH_ROOT + "Runtime/Core/Data/Behaviour/{0}.cs";
            public const string PATH_COMPONENT = PATH_ROOT + "Runtime/Core/Logic/Component/{0}.cs";
            public const string PATH_DATA_COMPONENT = PATH_ROOT + "Runtime/Core/Data/Component/{0}.cs";
            public const string PATH_MEMBER = PATH_ROOT + "Runtime/Core/Logic/Member/{0}.cs";
            public const string PATH_DATA_MEMBER = PATH_ROOT + "Runtime/Core/Data/Member/{0}.cs";

            public const string PATH_COPYFROM = PATH_ROOT + "Runtime/Core/Data/CopyFromExtensions.cs";
        }

        public static class Params
        {
            public const float CONST_UNIT_TIME = 5f;
            public const float CONST_UNIT_PIXEL = 500f;
            public const float CONST_COMPONENT_HEIGHT = 45f;
            public const float CONST_COMPONENT_DESC_HEIGHT = CONST_COMPONENT_HEIGHT * 0.6f;
            public const float CONST_COMPONENT_INTERNAL_SPACE = 3f;
            public const float CONST_EDITOR_TARGET_INTERNAL = 1f / 60f;
            public const float CONST_BEHAVIOUR_DRAW_TIME_MIN = 0.3f;
            public const float CONST_SPACING_UNIT = 10f;
            public const float CONST_SPACING_TENFOLD = CONST_SPACING_UNIT * 10f;
            public const string CONST_FOCUSED_GAMEOBJECT = "FOCUSED_GAMEOBJECT";
        }
    }
}