using UnityEngine;
using UnityEditor;


namespace UIDynamicEffect.Editor
{
    public static class Utility
    {
        public static void DrawLine(Vector2 start, Vector2 end, Color color = default, float thickness = 1f)
        {
            Vector3 s = new Vector3(start.x, start.y, 0);
            Vector3 e = new Vector3(end.x, end.y, 0);
            Handles.color = color;
            Handles.DrawLine(s, e, thickness);
        }

        public static void DrawDottedLine(Vector2 start, Vector2 end, Color color = default, float lenline = 3f, float lenspace = 1f, float thickness = 1f)
        {
            float lenunit = lenline + lenspace;

            float xoffsetall = end.x - start.x;
            float yoffsetall = end.y - start.y;

            float olenall = Mathf.Sqrt(xoffsetall * xoffsetall + yoffsetall * yoffsetall);
            float c = Mathf.CeilToInt(olenall / lenunit);

            float orn = c * lenunit / olenall;

            float xoffset = xoffsetall * orn / c;
            float yoffset = yoffsetall * orn / c;

            float r = lenline / lenunit;

            float dxoffset = xoffset * r;
            float dyoffset = yoffset * r;

            Vector3 s = Vector3.zero;
            Vector3 e = Vector3.zero;
            for (int i = 0; i < c; i++)
            {
                float sx = start.x + i * xoffset;
                float sy = start.y + i * yoffset;

                float ex = sx + dxoffset;
                float ey = sy + dyoffset;

                s.x = sx; s.y = sy; s.z = 0;
                e.x = ex; e.y = ey; e.z = 0;
                DrawLine(s, e, color, thickness);
            }
        }

        public static float GUI_FloatField(Rect rect, float value, float min = -1f, float max = -1f)
        {
            float r = EditorGUI.FloatField(rect, value);
            if (min < 0 || max > 0)
                r = Mathf.Clamp(r, min, max);
            return r;
        }

        public static float GUI_FloatField(Rect rect, float value, string key, float min = -1f, float max = -1f)
        {
            GUI.SetNextControlName(key);
            float r = EditorGUI.FloatField(rect, value);
            if (min > 0 || max > 0)
                r = Mathf.Clamp(r, min, max);
            if (GUI.GetNameOfFocusedControl().Equals(key))
                GUIUtility.keyboardControl = 0;
            return r;
        }
    }
}