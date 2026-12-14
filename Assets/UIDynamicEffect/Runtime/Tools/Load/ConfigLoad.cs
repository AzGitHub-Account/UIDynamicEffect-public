using System;


namespace UIDynamicEffect.Runtime
{
    public static class ConfigLoad
    {
        /// <summary>
        /// 异步
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="action"></param>
        public static void LoadDataAsync<T>(string relativePath, Action<T, LoadError> action) where T : class
        {
            LoadManager.Instance.LoadBytes(relativePath, (bytes, loadError) =>
            {
                if (bytes == null || loadError != LoadError.None)
                {
                    action(null, loadError);
                    return;
                }

                action(Serialization.Instance.Deserialize<T>(bytes), LoadError.None);
            });
        }

#if UNITY_EDITOR
        /// <summary>
        /// 同步
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public static T LoadDataSync<T>(string relativePath) where T : class
        {
            string url = LoadPath.GetEditorPath(relativePath);
            byte[] bytes = FileOperation.ReadFileAllBytes(url);

            if (bytes == null) return null;

            return Serialization.Instance.Deserialize<T>(bytes);
        }

        public static bool SaveConfig(string name, DataEntity dataEntity)
        {
            if (dataEntity == null || string.IsNullOrEmpty(name))
            {
                Log.Err(Language.Str_Save_Invalid_Param);
                return false;
            }

            byte[] bytes = Serialization.Instance.Serialize<DataEntity>(dataEntity);
            if (bytes == null || bytes.Length <= 0)
            {
                Log.Err(Language.Str_Serialize_Failed);
                return false;
            }

            string path = GetConfigPath(name, CacheType.Config);
            if (string.IsNullOrEmpty(path))
            {
                Log.Err("路径获取失败!");
                return false;
            }
            FileOperation.WriteAllBytes2File(path, bytes);
            return true;
        }

        public static void SaveCurve(string name, DataCurve curveConfig)
        {
            if (curveConfig == null) return;

            byte[] bytes = Serialization.Instance.Serialize(curveConfig);
            if (bytes == null || bytes.Length <= 0) return;

            string path = GetConfigPath(name, CacheType.Curve);
            FileOperation.WriteAllBytes2File(path, bytes);
        }

        public static void DelCurve(string name)
        {
            if (string.IsNullOrEmpty(name)) return;

            string path = GetConfigPath(name, CacheType.Curve);
            FileOperation.DeleteFile(path);
        }

        /// <summary>
        /// 获取配置文件路径
        /// </summary>
        /// <param name="name"></param>
        /// <param name="cacheType"></param>
        /// <returns>包含 (Application.streamAssetsPath) + (基于 CacheType 的目录) + name + ".bytes"</returns>
        public static string GetConfigPath(string name, CacheType cacheType)
        {
            string relativePath = GetRelativePath(name, cacheType);
            if (string.IsNullOrEmpty(relativePath)) return string.Empty;
            // return LoadPath.GetStreamingAssetsUrl(relativePath);
            return LoadPath.GetEditorPath(relativePath);
        }

        /// <summary>
        /// 通过名字和类型取到本地路径 streamAssetsPath 下
        /// </summary>
        /// <returns>基于 CacheType 的 '相对' 于 Application.streamingAssetsPath 的路径</returns>
        public static string GetRelativePath(string name, CacheType cacheType)
        {
            switch (cacheType)
            {
                case CacheType.Config: return ConstPath.GetConfigPath(name);
                case CacheType.Curve: return ConstPath.GetCurvePath(name);
                default: return string.Empty;
            }
        }
#endif
    }
}