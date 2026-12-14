using UnityEditor;
using UnityEngine;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public enum EditorRunState
    {
        Play = 1,
        Pause = 2,
        Resume = 3,
        Stop = 4,
    }

    public class DrawTimeBar
    {
        public float PlayTime => _playTime;

        private const float SliderStandardTime = 5f;
        private const string LoopToggleFocusName = "Focus_Loop_Toggle";
        private const string LoopStyleFocusName = "Focus_Loop_Style";

        private static readonly float _spacingUnit = ConstEditor.Params.CONST_SPACING_UNIT;
        private static readonly float _spacingTenfold = ConstEditor.Params.CONST_SPACING_TENFOLD;
        private static readonly float _spacing_Half = _spacingUnit * 0.5f;

        [Range(0f, 10f)]
        private float _playSpeed = 1f;
        [Range(0f, 10f)]
        private float _timeZoom = 1f;
        private float _playTime = 0f;
        private bool _isReplay = false;
        private bool _autoLoop = false;
        private DataMember _dataMember;
        private bool _noKeyboardFocus => GUIUtility.keyboardControl == 0;
        private static GUIStyle _timeBegin = new GUIStyle();
        private static GUIStyle _timeEnd = new GUIStyle();
        private EditorRunState _editorRunState = EditorRunState.Stop;
        public void DrawTimeBarArea(in Rect rect)
        {
            float x = rect.x;
            float y = rect.y;
            float width = rect.width;
            // float height = rect.height;

            // 背景框
            GUI.Box(new Rect(x, y, width, _spacingUnit * 8.5f), "");

            // 成员名
            GUI.Label(
                new Rect(
                    x + width * 0.5f,
                    y,
                    _spacingTenfold * 2f,
                    _spacingUnit * 2.5f
                ),
                _dataMember.Name);

            float baseY = _spacingUnit * 6.5f;
            float baseHeight = _spacingUnit * 2.5f;

            // 循环开关
            GUI.SetNextControlName(LoopToggleFocusName);
            _autoLoop = EditorGUI.ToggleLeft(
                new Rect(
                    x + _spacingUnit,
                    baseY,
                    _spacingTenfold,
                    baseHeight
                ),
                Language_Editor.Str_Play_Loop, _autoLoop);
            if (string.Equals(GUI.GetNameOfFocusedControl(), LoopToggleFocusName))
                GUIUtility.keyboardControl = 0;

            // 播放速度
            GUI.Label(
                new Rect(
                    x + _spacingTenfold * 1.3f,
                    baseY,
                    _spacingUnit * 6f,
                    baseHeight
                ),
                Language_Editor.Str_Play_Speed);
            _playSpeed = Mathf.Clamp(
                EditorGUI.FloatField(
                    new Rect(
                        x + _spacingTenfold * 2f,
                        baseY,
                        _spacingUnit * 3f,
                        baseHeight
                    ),
                _playSpeed),
                0f, _spacingUnit);

            // 时长倍率
            GUI.Label(
                new Rect
                (
                    x + _spacingTenfold * 2.5f,
                    baseY,
                    _spacingUnit * 6f,
                    baseHeight
                ),
                Language_Editor.Str_Play_Zoom);
            _timeZoom = Mathf.Clamp(
                EditorGUI.FloatField(
                    new Rect(
                        x + _spacingTenfold * 3.2f,
                        baseY,
                        _spacingUnit * 3f,
                        baseHeight
                    ),
                    _timeZoom
                ),
                0f,
                10f);

            Event e = Event.current;
            Rect r = new Rect(
                        x + _spacingTenfold * 4f,
                        baseY - _spacing_Half,
                        _spacingUnit * 5f,
                        _spacingUnit * 3f
                    );
            if (_editorRunState == EditorRunState.Play)
            {
                // 播放
                if (GUI.Button(r,
                    Language_Editor.Str_Pause) ||
                    (_noKeyboardFocus && e.type == EventType.KeyDown && e.keyCode == KeyCode.Space))
                {
                    _editorRunState = EditorRunState.Pause;
                    EventDispatcher.Instance.Publish(EventID.EditorMemberPlayStateChange, EditorRunState.Pause);
                }
            }
            else
            {
                if (_editorRunState == EditorRunState.Pause)
                {
                    // 恢复
                    if (GUI.Button(r,
                        Language_Editor.Str_Resume) ||
                        (_noKeyboardFocus && e.type == EventType.KeyDown && e.keyCode == KeyCode.Space))
                    {
                        if (_editorRunState == EditorRunState.Pause)
                            _editorRunState = EditorRunState.Play;
                        EventDispatcher.Instance.Publish(EventID.EditorMemberPlayStateChange, EditorRunState.Resume);
                    }
                }
                else
                {
                    // 播放
                    if (GUI.Button(r,
                        Language_Editor.Str_Play) ||
                        (_noKeyboardFocus && e.type == EventType.KeyDown && e.keyCode == KeyCode.Space))
                    {
                        if (_editorRunState == EditorRunState.Stop)
                            _playTime = 0f;
                        _editorRunState = EditorRunState.Play;
                        EventDispatcher.Instance.Publish(EventID.EditorMemberPlayStateChange, EditorRunState.Play);
                    }
                }
            }
            if (_playTime > 0 && _editorRunState != EditorRunState.Stop)
                // 停止
                if (GUI.Button(
                    new Rect(
                        x + _spacingTenfold * 4.8f,
                        baseY - _spacing_Half,
                        _spacingUnit * 5f,
                        _spacingUnit * 3f
                    ),
                    Language_Editor.Str_Stop) ||
                    (_noKeyboardFocus && e.type == EventType.KeyDown && e.keyCode == KeyCode.S))
                { Stop(); }

            // 时间条
            // EditorGUI.BeginChangeCheck();
            float max = GetSliderMax();
            float cur = Mathf.Min(_playTime, max);
            GUI.HorizontalSlider(
                new Rect(
                    x + _spacingUnit,
                    y + _spacingUnit * 2f,
                    width - _spacingUnit * 2f,
                    _spacingUnit * 5f
                ),
                cur,
                0f,
                max);
            // if (EditorGUI.EndChangeCheck()) { }

            // 当前播放时间点刻度线
            float linex = x + _spacingUnit;
            Utility.DrawLine(
                new Vector2(linex, y + _spacingUnit * 2.8f),
                new Vector2(linex, y + _spacingUnit * 5f),
                Color.black,
                0.6f);

            GUI.Label(
                new Rect(
                    x + _spacingUnit * 1.3f,
                    y + _spacingUnit * 3f,
                    _spacingUnit * 3.5f,
                    _spacingUnit * 2.5f
                ),
                "0s",
                _timeBegin);

            linex = x + width - _spacingUnit;
            Utility.DrawLine(
                new Vector2(linex, y + _spacingUnit * 2.8f),
                new Vector2(linex, y + _spacingUnit * 5f),
                Color.black,
                0.6f);

            GUI.Label(
                new Rect(
                    x + width - _spacingUnit * 5f,
                    y + _spacingUnit * 3f,
                    _spacingUnit * 3.5f,
                    _spacingUnit * 2.5f
                ),
                $"{max}s",
                _timeEnd);

            DrawMemberPropertyArea(in rect);
        }

        private void DrawMemberPropertyArea(in Rect rect)
        {
            float x = rect.x;
            float y = rect.y;
            float width = rect.width;
            float height = rect.height;

            // 区域背景
            GUI.Box(new Rect(x, y + _spacingUnit * 9f, width, height - _spacingUnit * 9f), "");

            // 小标题 : "xxx成员属性"
            GUI.Label(
                new Rect(
                    x + _spacingUnit * 3f,
                    y + _spacingUnit * 9.5f,
                    _spacingTenfold * 2.4f,
                    _spacingUnit * 2.5f
                ),
                string.Format(Language_Editor.Str_Format_Member_Property, _dataMember.Name));

            // 成员总时长
            GUI.Label(
                new Rect(
                    x + _spacingUnit,
                    y + _spacingTenfold * 1.2f,
                    _spacingTenfold,
                    _spacingUnit * 2.5f
                ),
                string.Format("{0}: {1}s", Language_Editor.Str_Time, _dataMember.Time));

            // 循环样式
            GUI.Label(
                new Rect(
                    x + _spacingTenfold * 1.3f,
                    y + _spacingTenfold * 1.2f,
                    _spacingUnit * 6f,
                    _spacingUnit * 2.5f
                ),
                Language_Editor.Str_Loop_Style);
            // 循环样式 - Popup
            GUI.SetNextControlName(LoopStyleFocusName);
            _dataMember.Loop = (LoopMode)EditorGUI.EnumPopup(
                new Rect(
                    x + _spacingTenfold * 1.9f,
                    y + _spacingTenfold * 1.23f,
                    _spacingUnit * 8f,
                    _spacingUnit * 2.5f
                ),
                _dataMember.Loop);
            if (GUI.GetNameOfFocusedControl().Equals(LoopStyleFocusName))
                GUIUtility.keyboardControl = 0;
        }

        private float GetSliderMax()
        {
            return Mathf.Max(Mathf.Ceil(_dataMember.Time / SliderStandardTime) * SliderStandardTime, SliderStandardTime) * _timeZoom;
        }

        public float GetDeltaTime_Speed(float dt)
        {
            return dt * _playSpeed;
        }

        private void EditorUpdate(float dt)
        {
            if (_editorRunState == EditorRunState.Play)
            {
                _playTime += GetDeltaTime_Speed(dt);

                float max = GetSliderMax();
                float time = _dataMember != null ? _dataMember.Time : 0;
                float once = _autoLoop ? Mathf.Min(time, max) : max;
                if (_playTime >= once)
                {
                    if (_isReplay)
                    {
                        _isReplay = false;
                        _playTime = 0f;
                    }
                    else
                    {
                        // mPlayTime = max;
                        _playTime = once;
                        if (_autoLoop)
                        {
                            _isReplay = true;
                        }
                        else
                        {
                            _editorRunState = EditorRunState.Stop;
                            Stop();
                        }
                    }
                }
            }
            EventDispatcher.Instance.Publish(EventID.EditorUpdate, _playTime);
        }

        public void Stop()
        {
            _playTime = 0f;
            _editorRunState = EditorRunState.Stop;
            EventDispatcher.Instance.Publish(EventID.EditorMemberPlayStateChange, EditorRunState.Stop);
        }
        public void RefreshMember(DataMember dataMember)
        {
            _dataMember = dataMember;
        }

        public void Init()
        {
            _timeBegin.alignment = TextAnchor.MiddleLeft;
            _timeEnd.alignment = TextAnchor.MiddleRight;

            _playTime = 0f;

            UpdateDriveEditor.Init(EditorUpdate);
        }

        public void Clear()
        {
            UpdateDriveEditor.Destroy();
            _dataMember = null;
        }
    }
}