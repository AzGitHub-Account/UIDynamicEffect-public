


namespace UIDynamicEffect.Runtime
{
    public enum EventID
    {
#if UNITY_EDITOR
        PrefabInfoChange = 0,
        OnMemberChange,
        EntityConfigSave,
        EditorUpdate,
        EditorMemberPlayStateChange,
        DataMemberChange,
        EditorCurveChange,
#endif
        RuntimeEmpty = 1000,
        Call,
    }
}