using System;
using System.IO;
using UnityEngine;

namespace UIDynamicEffect.Runtime
{
    public static class LoadPath
    {
        /// <summary>
        /// 返回可直接传给 UnityWebRequest.Get(url) 用的路径
        /// </summary>
        public static string GetUrl(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                throw new ArgumentException("relativePath is null or empty", nameof(relativePath));

            relativePath = relativePath.Replace('\\', '/').TrimStart('/');

#if UNITY_ANDROID || UNITY_OPENHARMONY || UNITY_WEBGL
            // Android / Harmony : streamingAssetsPath 本身就是 jar: 或 URL 形式, 直接拼
            // 仅替换形参 relativePath 的 '\\' 为 '/'
            return Application.streamingAssetsPath + "/" + relativePath;
#else
            // iOS / macOS / Windows / Linux / Editor : 本地路径, 转成 file:/// URI
            string rawPath = Path.Combine(Application.streamingAssetsPath, relativePath).Replace('\\', '/');
            return new Uri(rawPath).AbsoluteUri;
#endif
        }

#if UNITY_EDITOR
        /// <summary>
        /// 仅编辑器下: 返回本地文件系统路径
        /// </summary>
        public static string GetEditorPath(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                throw new ArgumentException("relativePath is null or empty", nameof(relativePath));

            relativePath = relativePath.Replace('\\', '/').TrimStart('/');
            return Path.Combine(Application.streamingAssetsPath, relativePath).Replace('\\', '/');
        }
#endif
    }
}