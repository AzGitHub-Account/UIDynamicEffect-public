using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public class DrawComponent
    {
        private const float ComponentHeight = ConstEditor.Params.CONST_COMPONENT_HEIGHT;
        private const float ComponentDescHeight = ConstEditor.Params.CONST_COMPONENT_DESC_HEIGHT;
        private const float ComponentSpace = 10f;
        private const float ComponentDescWidth = 230f;
        private const float ComponentTimeHeaderHeight = 40f;
        // 标准单位像素 - 缩放像素基数
        private const float UnitPixel = ConstEditor.Params.CONST_UNIT_PIXEL;
        // 标准单位时长 - 缩放时长基数
        private const float UnitSeconds = ConstEditor.Params.CONST_UNIT_TIME;
        private const float PixelPerTime = UnitPixel / UnitSeconds;
        private const string FocusedGameObject = ConstEditor.Params.CONST_FOCUSED_GAMEOBJECT;

        private static readonly float _spacingUnit = ConstEditor.Params.CONST_SPACING_UNIT;
        private static readonly float _spacingTenfold = ConstEditor.Params.CONST_SPACING_TENFOLD;
        private static readonly float _spacing_Half = _spacingUnit * 0.5f;
        private static readonly Type _tGameObject = typeof(GameObject);

        private int _componentDelIndex = -1;
        private float _timeStartPos = 0f;
        private float _totalTime = UnitSeconds;
        private float _contentHeight = 0f;
        private float _timeAreaZoom = 1f;
        private float _realBehaviourContentWidth = 0f;
        private float _totalPixel => _totalTime * PixelPerTime * _timeAreaZoom;
        private Transform _root;
        private Vector2 _behavioursPos = Vector2.zero;
        private Vector2 _componentsPos = Vector2.zero;
        private Vector2 _lineStart = Vector2.zero;
        private Vector2 _lineEnd = Vector2.zero;
        private Zoom _zoom = new Zoom();
        private List<DataComponent> _dataComponents;
        private List<ComponentInfo> _componentInfos = new List<ComponentInfo>();
        private DrawBehaviourParams _drawBehaviourParams = new DrawBehaviourParams();
        public void DrawComponentsArea(in Rect rect, float playTime)
        {
            float x = rect.x;
            float y = rect.y;
            float width = rect.width;
            float height = rect.height;
            GUI.Box(rect, "");

            Rect rectViewport = new Rect(
                x + _spacing_Half,
                y + _spacing_Half,
                width - _spacingUnit,
                height - _spacingUnit);

            _timeStartPos = x + ComponentDescWidth + _spacing_Half;
            Utility.DrawLine(
                new Vector2(_timeStartPos, y + ComponentTimeHeaderHeight + _spacing_Half),
                new Vector2(_timeStartPos, y + height - _spacingUnit),
                Color.gray,
                0.35f);

            Rect rectContent = new Rect(
                x + _spacing_Half,
                y + _spacing_Half,
                ComponentDescWidth,
                _contentHeight + ComponentHeight + ComponentTimeHeaderHeight);

            // 纵向操作适用性不高
            // float cpyMax = rectContent.height - r.height;
            // mComponentsPos = Drag._Drag(Event.current, in r, mComponentsPos, 0f, cpyMax);
            _componentsPos = GUI.BeginScrollView(rectViewport, _componentsPos, rectContent, false, true);

            // Component
            bool componentChange = false;
            float componentY = rectViewport.y + ComponentTimeHeaderHeight;
            float lineStartX = x + 10f;
            float lineEndX = rectViewport.x + rectViewport.width - _spacingUnit * 0.3f;
            _lineStart.x = lineStartX;
            _lineEnd.x = lineEndX;
            int c = _componentInfos.Count;
            for (int i = 0; i < c; i++)
            {
                _lineStart.y = componentY;
                _lineEnd.y = componentY;
                Utility.DrawLine(_lineStart, _lineEnd, Color.black, 0.45f);
                var info = _componentInfos[i];

                // 序号 (暂时不支持reorder)
                GUI.Label(
                    new Rect(
                        x + _spacingUnit,
                        componentY,
                        _spacingUnit * 3.5f,
                        _spacingUnit * 3.5f
                    ),
                    i.ToString());

                // GameObject
                GUI.SetNextControlName(FocusedGameObject);
                GameObject o = (GameObject)EditorGUI.ObjectField(
                    new Rect(
                        x + _spacingUnit * 4f,
                        componentY,
                        _spacingTenfold * 1.5f,
                        ComponentDescHeight
                    ),
                    info.Target,
                    _tGameObject,
                    true);
                if (o != info.Target)
                {
                    bool valid = info.UpdateGameObject(o);
                    if (!valid)
                    {
                        if (EditorUtility.DisplayDialog(
                            Language_Editor.Str_Failed,
                            string.Format(
                                Language_Editor.Str_Check_Is_Node,
                                o != null ?
                                o.name :
                                string.Empty,
                                _root != null ?
                                _root.name :
                                string.Empty
                            ),
                            Language_Editor.Str_Confirm))
                        { EditorGUIUtility.PingObject(o); }
                    }
                    else
                        componentChange = true;
                }
                if (string.Equals(GUI.GetNameOfFocusedControl(), FocusedGameObject, StringComparison.Ordinal))
                    GUIUtility.keyboardControl = 0;

                // 所选节点路径
                // GUI.TextArea(
                EditorGUI.SelectableLabel(
                    new Rect(
                        x + _spacingUnit * 6f,
                        componentY + ComponentDescHeight + _spacingUnit * 0.75f,
                        _spacingTenfold * 1.5f,
                        ComponentDescHeight - _spacingUnit
                    ),
                    info.Path);

                // 移除
                if (GUI.Button(new Rect(x + _spacingTenfold * 1.9f, componentY, ComponentDescHeight, ComponentDescHeight), "-"))
                    if (EditorUtility.DisplayDialog(
                        Language_Editor.Str_Remove,
                        Language_Editor.Str_Remove_AllLines,
                        Language_Editor.Str_Confirm,
                        Language_Editor.Str_Cancel))
                    { _componentDelIndex = i; }

                componentY += info.Height + ComponentSpace;
            }

            _lineStart.y = componentY;
            _lineEnd.y = componentY;
            Utility.DrawLine(_lineStart, _lineEnd, Color.black, 0.45f);

            if (GUI.Button(new Rect(x + _spacingUnit, componentY, _spacingUnit * 3.5f, _spacingUnit * 3.5f), "+"))
            {
                DataComponentNormal normal = Pool.Instance.Get<DataComponentNormal>();
                AddComponentInfo(normal);
                _dataComponents.Add(normal);
            }
            DrawBehavioursArea(in rect, playTime);
            GUI.EndScrollView();

            if (_componentDelIndex >= 0)
            {
                DelComponentInfo(_componentDelIndex);
                _componentDelIndex = -1;
            }

            if (componentChange)
                OnComponentDataChanged();
        }

        private void DrawTimeMark(float time, float startY, float height)
        {
            float x = TimeTools.T2P(time, _timeStartPos, _totalPixel, _totalTime);
            Utility.DrawLine(new Vector2(x, startY), new Vector2(x, startY + height), Color.gray, 0.3f);
            GUI.Label(new Rect(x, startY - _spacing_Half, _spacingUnit * 3f, _spacingUnit * 2.5f), $"{time} s");
        }

        private void DrawPlayTimeMark(float playTime, float startY, float height)
        {
            float x = TimeTools.T2P(playTime, _timeStartPos, _totalPixel, _totalTime);
            Utility.DrawLine(new Vector2(x, startY), new Vector2(x, startY + height), Color.green, 0.4f);
            Color o = GUI.color;
            GUI.color = Color.green;
            GUI.Label(new Rect(x, startY - _spacingUnit * 1.5f, _spacingUnit * 5f, _spacingUnit * 2.5f), $"{playTime:F2}s");
            GUI.color = o;
        }

        private void DrawMarks(float startY, float height)
        {
            float v = Mathf.Floor(_timeAreaZoom * 20) * 0.05f;
            float t = TimeTools.P2T(_realBehaviourContentWidth, _totalPixel, _totalTime);
            int c = Mathf.CeilToInt(t * v);
            for (int i = 0; i <= c; i++)
                DrawTimeMark(i / v, startY, height);
        }

        private void DrawBehavioursArea(in Rect rect, float playTime)
        {
            float x = rect.x;
            float y = rect.y;
            float width = rect.width;
            // float height = rect.height;

            // Behaviours
            float bx = x + ComponentDescWidth + _spacing_Half;
            float viewportWidth = width + ComponentDescWidth - _spacingUnit * 2f;
            float viewportY = y + _spacing_Half;
            Rect rectViewport = new Rect(
                bx,
                viewportY,
                viewportWidth,
                _contentHeight + ComponentHeight * 0.8f + ComponentTimeHeaderHeight);

            float zoom = _zoom.Horizontal(Event.current, in rectViewport);
            if (zoom != _timeAreaZoom) _timeAreaZoom = zoom;

            float behaviourContentWidth = Mathf.Max(rectViewport.width, _totalPixel);
            _realBehaviourContentWidth = behaviourContentWidth;
            Rect rectContent = new Rect(
                bx,
                viewportY,
                behaviourContentWidth,
                _contentHeight);

            float bpxMax = behaviourContentWidth - viewportWidth;
            _behavioursPos = Drag.ProcessDrag(Event.current, in rectViewport, _behavioursPos, bpxMax, 0f);
            _behavioursPos = GUI.BeginScrollView(rectViewport, _behavioursPos, rectContent, true, false);

            float startY = viewportY + ComponentTimeHeaderHeight;
            // float componentY = rectViewport.y + fComponentTimeHeaderHeight;
            float componentY = startY;
            int c = _componentInfos.Count;
            for (int i = 0; i < c; i++)
            {
                ComponentInfo info = _componentInfos[i];
                Rect r = new Rect(bx, componentY, behaviourContentWidth, ComponentHeight);

                _drawBehaviourParams.TotalTime = _totalTime;
                _drawBehaviourParams.TotalPixel = _totalPixel;
                _drawBehaviourParams.TimeStartPos = _timeStartPos;
                _drawBehaviourParams.AreaStartY = componentY;
                _drawBehaviourParams._ComponentInfo = info;
                info.DrawBehaviour(in r, _drawBehaviourParams);

                componentY += info.Height + ComponentSpace;
            }

            float over = ComponentTimeHeaderHeight * 0.6f;
            float overOffset = y + over;
            float addHeight = ComponentTimeHeaderHeight - over + ComponentSpace;
            DrawMarks(overOffset, _contentHeight + addHeight);

            over = ComponentTimeHeaderHeight * 0.4f;
            addHeight = ComponentTimeHeaderHeight - over + ComponentSpace;
            DrawPlayTimeMark(playTime, overOffset, _contentHeight + addHeight);

            GUI.EndScrollView();
        }

        private void CallMemberChange()
        {
            EventDispatcher.Instance.Publish(EventID.DataMemberChange);
        }

        private void CalcTotalTime()
        {
            _totalTime = 0f;
            for (int i = 0; i < _componentInfos.Count; i++)
                _totalTime = Mathf.Max(_totalTime, _componentInfos[i].Time);

            if (_totalTime <= 0)
                _totalTime = UnitSeconds;
        }

        private void CollectBehaviourInfos()
        {
            foreach (ComponentInfo componentInfo in _componentInfos)
                Pool.Instance.Recycle(componentInfo);
            _componentInfos.Clear();
            _contentHeight = 0f;
            if (_dataComponents == null) return;
            foreach (DataComponent dataComponent in _dataComponents)
            {
                if (dataComponent is DataComponentNormal normal)
                    AddComponentInfo(normal);
                else
                    // 专有类型暂未扩展
                    Log.Err("[DrawComponent] 类型转换失败! " + dataComponent.ToString());
            }
            CalcTotalTime();
        }

        private void OnComponentInfoHeightChanged(float offset)
        {
            _contentHeight += offset;
        }

        private void OnComponentDataChanged()
        {
            CallMemberChange();
        }

        private void AddComponentInfo(DataComponentNormal normal)
        {
            ComponentInfo componentInfo = Pool.Instance.Get<ComponentInfo>();
            componentInfo.Init(normal, _root, OnComponentInfoHeightChanged, OnComponentDataChanged);
            _componentInfos.Add(componentInfo);
            _contentHeight += componentInfo.Height;
            if (_componentInfos.Count > 1)
                _contentHeight += ComponentSpace;
        }

        private void DelComponentInfo(int index)
        {
            ComponentInfo componentInfo = _componentInfos[index];
            _contentHeight -= componentInfo.Height;
            if (_componentInfos.Count > 1)
                _contentHeight -= ComponentSpace;
            _componentInfos.RemoveAt(index);
            _dataComponents.RemoveAt(index);
            Pool.Instance.Recycle(componentInfo);
            CalcTotalTime();
        }

        public void Init()
        {
            _contentHeight = 0f;
            _componentsPos = Vector2.zero;
            _behavioursPos = Vector2.zero;
            _timeAreaZoom = 1f;
            _zoom.Init(ZoomCheckType.ScrollWheel, 0.1f, 10f);
            Drag.Init();
            _drawBehaviourParams.Init();
        }

        public void RefreshComponents(List<DataComponent> dataComponents, Transform root)
        {
            _dataComponents = dataComponents;
            _root = root;
            CollectBehaviourInfos();
        }

        public void Clear()
        {
            EventDispatcher.Instance.Publish(EventID.DataMemberChange);
            _drawBehaviourParams.Clear();
            Drag.Clear();
            _zoom.Clear();
            _dataComponents = null;
            _root = null;

            foreach (var info in _componentInfos)
                Pool.Instance.Recycle(info);
            _componentInfos.Clear();
        }
    }
}