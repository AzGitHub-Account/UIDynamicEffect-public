using UnityEditor;
using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public class CurveWindow : EditorWindow
    {
        private static string _currName = string.Empty;
        private static EditorWindow _window;
        [MenuItem("动效编辑器/打开曲线编辑窗口")]
        private static void OpenCurveWindow()
        {
            _window = GetWindow<CurveWindow>();
            _window.Show(true);
            _window.Repaint();
            _window.minSize = new Vector2(300f, 200f);
            _window.titleContent = new GUIContent("曲线编辑窗口");
        }

        public static void Open(string name)
        {
            _currName = name;
            OpenCurveWindow();
        }

        public static void CloseWindow()
        {
            if (_window != null)
            {
                _window.Close();
                _window = null;
            }
        }

        private void OnEnable()
        {
            LoadInfos();
        }

        private void OnDisable()
        {
            _curveInfos.Clear();
            _currName = string.Empty;
        }

        private void LoadInfos()
        {
            // string path = LoadPath.GetStreamingAssetsUrl(ConstPath.PATH_CURVE_ROOT);
            string path = LoadPath.GetEditorPath(ConstPath.PATH_CURVE_ROOT);
            string[] files = Directory.GetFiles(path, "*" + ConstPath.CONFIG_FILE_SUFFIX);
            foreach (string file in files)
            {
                string name = Path.GetFileNameWithoutExtension(file);
                CurveInfo curveInfo = new CurveInfo(name);
                curveInfo.Load();
                if (curveInfo != null)
                    _curveInfos.Add(curveInfo);
                if (!string.IsNullOrEmpty(_currName) && _currName.Equals(name))
                    _expandIndex = _curveInfos.Count - 1;
            }
        }


        private const float _heightName = 30f;
        private const float _heightDetail = 200f;
        private const float _widthMin = 200f;
        private const float _heightMin = 200f;
        private const float _space = 5f;
        private int _expandIndex = int.MaxValue;
        private Vector2 _scrollViewPos = Vector2.zero;
        private static readonly float _spacingUnit = ConstEditor.Params.CONST_SPACING_UNIT;
        private static readonly float _spacing4p5 = _spacingUnit * 4.5f;
        private List<CurveInfo> _curveInfos = new List<CurveInfo>();
        public void OnGUI()
        {
            var rect = _window.position;

            float width = rect.width;
            float height = rect.height;

            int c = _curveInfos.Count;

            float hViewport = c * _heightName + (c - 1) * _space + (_expandIndex > 0 ? _heightDetail : 0);

            Rect rectScrollView = new Rect(_spacingUnit, _spacingUnit, Mathf.Max(0f, width - _spacingUnit * 2f), Mathf.Max(_heightMin, height - _spacingUnit * 6f));
            Rect rectViewport = new Rect(_spacingUnit, _spacingUnit, Mathf.Max(0f, width - _spacingUnit * 3.5f), hViewport);
            _scrollViewPos = GUI.BeginScrollView(rectScrollView, _scrollViewPos, rectViewport, false, true);

            int remove = -1;
            for (int i = 0; i < _curveInfos.Count; i++)
            {
                CurveInfo info = _curveInfos[i];

                float buttonY = _spacingUnit + i * _heightName + Mathf.Max(0f, i * _space + (i > _expandIndex ? _heightDetail : 0f));
                float buttonWidth = Mathf.Max(width - _spacingUnit * 4f, _widthMin);
                if (GUI.Button(
                    new Rect(
                        _spacingUnit,
                        buttonY,
                        buttonWidth,
                        _heightName
                    ), info.Name))
                { _expandIndex = _expandIndex == i ? int.MaxValue : i; }

                if (_expandIndex == i)
                {
                    float detailX = _spacingUnit * 2f;
                    float detailY = buttonY + _heightName;
                    float detailWidth = buttonWidth - _spacingUnit * 2f;
                    float detailHeight = _spacingUnit * 4f;

                    Rect r = new Rect(detailX, detailY, detailWidth, detailHeight);

                    if (info != null && info._dataCurve != null)
                        info._dataCurve.Curve = EditorGUI.CurveField(r, info._dataCurve.Curve);

                    r.y += _spacing4p5;
                    info.EditName = GUI.TextField(r, info.EditName);

                    r.y += _spacing4p5;
                    r.height = _spacingUnit * 2.5f;
                    if (GUI.Button(r, Language_Editor.Str_Remove) &&
                        EditorUtility.DisplayDialog(
                            Language_Editor.Str_Remove,
                            string.Format(Language_Editor.Str_ConfirmDelete, info.Name),
                            Language_Editor.Str_Remove,
                            Language_Editor.Str_Cancel))
                    { remove = i; }

                    r.y += _spacing4p5;
                    if (GUI.Button(r, Language_Editor.Str_Save))
                        SaveCurveConfig(info);
                }
            }
            GUI.EndScrollView();

            if (GUI.Button(new Rect(_spacingUnit, height - _spacingUnit * 5f, width - _spacingUnit * 2f, _spacingUnit * 4f), "+"))
            {
                AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
                CurveInfo info = new CurveInfo($"Curve{DateTime.Now.ToString("yyMMddHHmmss")}", curve);
                _curveInfos.Add(info);
                _expandIndex = _curveInfos.Count - 1;
                SaveCurveConfig(info);
            }

            if (remove >= 0 && remove < _curveInfos.Count)
                DelCurveConfig(_curveInfos[remove]);
        }

        private void SaveCurveConfig(CurveInfo info)
        {
            string editName = info.EditName;
            if (string.IsNullOrEmpty(editName) && EditorUtility.DisplayDialog("曲线保存失败", "曲线名为空,请检查.", Language_Editor.Str_Confirm))
                return;

            foreach (var curveInfo in _curveInfos)
                if (curveInfo != info &&
                    curveInfo.IsSame(editName) &&
                    EditorUtility.DisplayDialog("曲线保存失败", $"曲线名称 \"{editName}\" 已存在", Language_Editor.Str_Confirm))
                { return; }

            if (!info.Name.Equals(info.EditName))
            {
                // 删掉原名称对应文件
                ConfigLoad.DelCurve(info.Name);
                Log.Normal("Curve : Del:" + info.Name);
                info.UseEditName();
            }

            ConfigLoad.SaveCurve(ConfigCache.GetName(info.Name), info._dataCurve);
            Log.Normal("Curve : Save:" + info.Name);
            AssetDatabase.Refresh();
            // 数据层 - 重新Load曲线数据
            string relativePath = ConstPath.GetCurvePath(info.Name);
            ConfigCache.Instance.ReloadSync<DataCurve>(info.Name);
            EventDispatcher.Instance.Publish(EventID.EditorCurveChange, info.Name);
        }

        private void DelCurveConfig(CurveInfo info)
        {
            if (info == null) return;
            if (string.IsNullOrEmpty(info.Name)) { Log.Err("删除曲线: 曲线名为空!"); return; }

            ConfigCache.Instance.Unload<DataCurve>(info.Name);

            ConfigLoad.DelCurve(info.Name);
            AssetDatabase.Refresh();
            EventDispatcher.Instance.Publish(EventID.EditorCurveChange, info.Name);
            _curveInfos.Remove(info);
            _expandIndex = int.MaxValue;
        }
    }
}