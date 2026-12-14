using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public enum LogLevel
    {
        None = 0,
        Normal = 1 << 1,
        Warn = 1 << 2,
        Err = 1 << 3,
    }

    public static class Log
    {
        public static void Normal(object message)
        {
            if (DefineConfig.DEFINE_LOG_ENABLE && ((DefineConfig.DEFINE_LOG_LEVEL & LogLevel.Normal) == LogLevel.Normal))
                Debug.Log(_prefix + message);
        }

        public static void Warn(object message)
        {
            if (DefineConfig.DEFINE_LOG_ENABLE && ((DefineConfig.DEFINE_LOG_LEVEL & LogLevel.Warn) == LogLevel.Warn))
                Debug.LogWarning(_prefix + message);
        }

        public static void Err(object message)
        {
            if (DefineConfig.DEFINE_LOG_ENABLE && ((DefineConfig.DEFINE_LOG_LEVEL & LogLevel.Err) == LogLevel.Err))
                Debug.LogError(_prefix + message);
        }

        private const string _prefix = "[UIDynamicEffect] ";
    }
}