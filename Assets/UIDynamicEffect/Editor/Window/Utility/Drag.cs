using UnityEngine;


namespace UIDynamicEffect.Editor
{
    public static class Drag
    {
        public static void Init() { }

        public static void Clear() { }

        private static bool _isDrag = false;
        private static int _panControlID;
        public static Vector2 ProcessDrag(Event e, in Rect rect, Vector2 pos, float xMax, float yMax)
        {
            if (e.type == EventType.MouseDown && e.button == 2 & rect.Contains(e.mousePosition))
            {
                _isDrag = true;
                _panControlID = GUIUtility.GetControlID(FocusType.Passive);
                GUIUtility.hotControl = _panControlID;
                e.Use();
            }
            if (e.isMouse && e.button == 2 && rect.Contains(e.mousePosition))
            {
                pos.x = Mathf.Clamp(pos.x - e.delta.x, 0, xMax);
                pos.y = Mathf.Clamp(pos.y - e.delta.y, 0, yMax);
            }
            if ((_isDrag && GUIUtility.hotControl == _panControlID && e.rawType == EventType.MouseUp) ||
                (e.type == EventType.MouseUp && e.button == 2))
            {
                _isDrag = false;
                GUIUtility.hotControl = 0;
                e.Use();
            }
            if (_isDrag && e.type == EventType.Repaint)
                UnityEditor.EditorGUIUtility.AddCursorRect(rect, UnityEditor.MouseCursor.Pan);
            return pos;
        }
    }
}