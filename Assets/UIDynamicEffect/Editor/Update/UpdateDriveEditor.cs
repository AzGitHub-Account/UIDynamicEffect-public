using UnityEditor;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public static class UpdateDriveEditor
    {
        // Window.Update;
        private static Delegates.UpdateHandler _onUpdateDelegate_dt;
        private static bool _inited = false;
        public static void Init(Delegates.UpdateHandler handler)
        {
            if (_inited) { return; }
            _onUpdateDelegate_dt = handler;
            EditorApplication.update += OnUpdate;
            _inited = true;
        }

        public static void Destroy()
        {
            if (!_inited) { return; }
            EditorApplication.update -= OnUpdate;
            _onUpdateDelegate_dt = null;
            _inited = false;
        }

        private static double _timeStamp;
        public static void OnUpdate()
        {
            double current = EditorApplication.timeSinceStartup;
            float dt = (float)(current - _timeStamp);
            if (dt < ConstEditor.Params.CONST_EDITOR_TARGET_INTERNAL)
                return;

            _timeStamp = current;
            _onUpdateDelegate_dt?.Invoke(dt);
        }
    }
}