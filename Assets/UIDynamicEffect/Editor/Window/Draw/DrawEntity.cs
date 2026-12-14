using UnityEngine;
using UIDynamicEffect.Runtime;
using UnityEditor;

namespace UIDynamicEffect.Editor
{
    public class DrawEntity
    {
        public void Init()
        {
            _titleStyle.alignment = TextAnchor.MiddleCenter;
        }

        public void Clear()
        {
        }

        private static readonly float _spacingUnit = ConstEditor.Params.CONST_SPACING_UNIT;
        private static GUIStyle _titleStyle = new GUIStyle();
        public void Draw(in Rect rect, PrefabInfo prefabInfo)
        {
            float x = rect.x;
            float y = rect.y;
            float width = rect.width;
            float height = rect.height;

            // 分割线
            float linex = x + width;
            Utility.DrawDottedLine(
                new Vector2(linex, y + _spacingUnit * 2f),
                new Vector2(linex, y + height),
                Color.black,
                _spacingUnit * 2.5f,
                _spacingUnit * 0.5f,
                0.9f);

            // 标题
            GUI.Label(new Rect(
                x + _spacingUnit,
                y + _spacingUnit * 3.5f,
                width - _spacingUnit * 6f,
                _spacingUnit * 3f),
                Language_Editor.Str_Select_PrefabInfo,
                _titleStyle);

            // Button - PingObject
            if (GUI.Button(new Rect(
                x + width - _spacingUnit * 5.8f,
                y + _spacingUnit * 3.8f,
                _spacingUnit * 2.5f,
                _spacingUnit * 2.5f),
                "⊙"))
                prefabInfo.Ping();

            float startX = x + _spacingUnit;
            // Info -> Name
            GUI.Label(new Rect(
                startX,
                y + _spacingUnit * 6f,
                width - _spacingUnit * 2.0f,
                _spacingUnit * 1.5f),
                string.Format(Language_Editor.Str_Format_Name, prefabInfo.Name));

            // GUID
            float startY = y + _spacingUnit * 8f;
            GUI.Label(new Rect(
                startX,
                startY,
                _spacingUnit * 4f,
                _spacingUnit * 1.5f),
                "GUID: ");

            EditorGUI.LabelField(new Rect(
                x + _spacingUnit * 4.5f,
                startY,
                width - _spacingUnit * 5.5f,
                _spacingUnit * 4.5f),
                prefabInfo.GUID);

            // 路径
            startY = y + _spacingUnit * 13f;
            GUI.Label(new Rect(
                x + _spacingUnit,
                startY,
                _spacingUnit * 4f,
                _spacingUnit * 1.5f),
                Language_Editor.Str_Path);

            EditorGUI.SelectableLabel(new Rect(
                x + _spacingUnit * 4.5f,
                startY,
                width - _spacingUnit * 5.5f,
                _spacingUnit * 4.5f),
                prefabInfo.Path);

            // 保存
            if (GUI.Button(new Rect(
                x + _spacingUnit * 4.5f,
                y + _spacingUnit * 18.5f,
                Mathf.Max(width - _spacingUnit * 10f, 0f),
                _spacingUnit * 3f),
                Language_Editor.Str_Save))
                EventDispatcher.Instance.Publish(EventID.EntityConfigSave);

            // 分割线
            linex = x + _spacingUnit;
            float liney = rect.y + 230f;
            Utility.DrawDottedLine(
                new Vector2(linex, liney),
                new Vector2(linex + width - _spacingUnit * 2f, liney),
                Color.black,
                _spacingUnit * 1.5f,
                _spacingUnit * 0.5f,
                0.8f);
        }
    }
}