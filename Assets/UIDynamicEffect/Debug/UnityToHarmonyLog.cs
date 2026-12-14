using UnityEngine;

public class UnityToHarmonyLog : MonoBehaviour
{
#if !UNITY_EDITOR && UNITY_OPENHARMONY
    private OpenHarmonyJSObject logBridge;

    void Start()
    {
        logBridge = new OpenHarmonyJSObject("LogBridge");
        Application.logMessageReceived += OnLogMessage;
    }

    void OnLogMessage(string logString, string stackTract, LogType type)
    {
        string level = type switch
        {
            LogType.Log => "I",
            LogType.Warning => "W",
            LogType.Error => "E",
            LogType.Exception => "E",
            LogType.Assert => "E",
            _ => "I"
        };

        try
        {
            logBridge.Call("ForwardLog", level, logString);
        }
        catch
        {
            // 桥接失败时不要再打日志，防止递归
        }
    }

    void OnDestroy()
    {
        Application.logMessageReceived -= OnLogMessage;
    }
#endif
}
