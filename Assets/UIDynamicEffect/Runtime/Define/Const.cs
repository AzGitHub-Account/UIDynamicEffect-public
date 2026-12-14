


namespace UIDynamicEffect.Runtime
{
    public static class Const
    {
        public const int INVALID_RUNTIME_ID = 0;
        public const int INVALID_MESSAGEPACK_OBJECT_ID = -1;

        public const int POOL_ELEMENT_DEFAULT_MAX_COUNT = 20;
        public const string COMPONENT_TARGET_ROOT = "_TARGET_ROOT";

        /// <summary>
        /// 对于闲置数据的最小检查间隔
        /// </summary>
        public const float CONFIGCACHE_CHECK_INTERVAL = 20f;
        /// <summary>
        /// 对于闲置数据的最小释放间隔
        /// </summary>
        public const long CONFIGCACHE_UNLOAD_INTERVAL = 30L;
        /// <summary>
        /// 失效Player自检时长,比如删除了GameObject未Player.Unload
        /// </summary>
        public const float AUTO_CHECK_PLAYER_VALID_INTERVAL = 6f;
    }

    public static class ConstPath
    {
        /// <summary>
        /// UI根目录
        /// </summary>
        public const string PATH_UI_ROOT = "Assets/UI/Prefab/";

        /// <summary>
        /// 根目录
        /// </summary>
        public const string PATH_ROOT = "Assets/UIDynamicEffect/";

        /// <summary>
        /// 配置文件
        /// </summary>
        public static readonly string PATH_CONFIG_FILE_ROOT = "/ConfigFile/Configs/";
        public static readonly string CONFIG_FILE_SUFFIX = ".bytes";
        public static string GetConfigPath(string name) => System.IO.Path.Combine(PATH_CONFIG_FILE_ROOT, name.ToLower() + CONFIG_FILE_SUFFIX);

        /// <summary>
        /// 曲线根目录
        /// </summary>
        public static readonly string PATH_CURVE_ROOT = "/ConfigFile/Curves/";
        public static string GetCurvePath(string name) => System.IO.Path.Combine(PATH_CURVE_ROOT, name.ToLower() + CONFIG_FILE_SUFFIX);

        public const string STRING_FORMAT_META_SUFFIX = "{0}.meta";
    }
}