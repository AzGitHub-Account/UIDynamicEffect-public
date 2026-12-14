using UnityEditor;
using UnityEngine;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public class BehaviourWindow : EditorWindow
    {
        private static BehaviourWindow window;

        private bool _isDirty = false;
        private static GUIContent _titleContent = null;
        [SerializeReference]
        private DataBehaviour _dataBehaviour;
        private string _curCurveName = string.Empty;
        private AnimationCurve _curve => _curveConfig?.Get();
        private DataCurve _curveConfig;
        private SerializedObject _serializedObject;
        private SerializedProperty _serializedProperty;
        private SerializedProperty _serializedLoop;
        private EditorDelegate.OnBehaviourRemoved _onBehaviourRemoved;
        private EditorDelegate.OnDataBehaviourChanged _onDataBehaviourChanged;
        private ISubscriptionToken _onCurveChangeToken;

        public void ShowData(DataBehaviour normal,
            EditorDelegate.OnBehaviourRemoved removed,
            EditorDelegate.OnDataBehaviourChanged onDataBehaviourChanged)
        {
            if (window == null)
            {
                window = GetWindow<BehaviourWindow>();
                window.titleContent = new GUIContent(Language_Editor.Window_Behaviour_Name);
            }

            window.Show(true);
            window.SetData(normal);
            window.RegisterEvent(removed, onDataBehaviourChanged);
            _titleContent = new GUIContent(BehaviourPopup.GetDataBehaviourDesc(normal.GetType()));
            window.Repaint();
        }

        public void CloseWindow()
        {
            if (window != null)
            {
                window.UnRegisterEvent();
                window.Close();
            }
        }

        private void SetData(DataBehaviour normal)
        {
            _dataBehaviour = normal;
            _serializedObject = new SerializedObject(this);
            _serializedProperty = _serializedObject.FindProperty(nameof(_dataBehaviour));
            _serializedLoop = _serializedProperty.FindPropertyRelative("Loop");
            LoadCurve(normal.CurveName);
        }
        private void RegisterEvent(EditorDelegate.OnBehaviourRemoved removed,
            EditorDelegate.OnDataBehaviourChanged onDataBehaviourChanged)
        {
            _onBehaviourRemoved = removed;
            _onDataBehaviourChanged = onDataBehaviourChanged;
            _isDirty = true;
        }

        private void UnRegisterEvent()
        {
            _onBehaviourRemoved = null;
            _onDataBehaviourChanged = null;
        }

        private void OnEnable()
        {
            _onCurveChangeToken = EventDispatcher.Instance.Subscribe<string>(EventID.EditorCurveChange, OnCurveChanged);
        }

        private void OnDisable()
        {
            EventDispatcher.Instance.Unsubscribe(_onCurveChangeToken);
            _onCurveChangeToken = null;

            RecycleCurve();
            _titleContent = null;
            _dataBehaviour = null;
            _serializedObject = null;
            _serializedProperty = null;
            _onBehaviourRemoved = null;
            _onDataBehaviourChanged = null;
            window = null;
        }

        private void OnCurveChanged(string curveName)
        {
            if (_dataBehaviour != null)
                LoadCurve(_dataBehaviour.CurveName);
        }

        private void LoadCurve(string name)
        {
            RecycleCurve();
            _curCurveName = name;
            _curveConfig = ConfigCache.Instance.LoadSync<DataCurve>(name, CacheType.Curve);
        }

        private void RecycleCurve()
        {
            if (!string.IsNullOrEmpty(_curCurveName) && _curveConfig != null)
                ConfigCache.Instance.Recycle<DataCurve>(_curCurveName);

            _curCurveName = string.Empty;
            _curveConfig = null;
        }

        void OnGUI()
        {
            if (_serializedProperty == null)
                return;

            int originLoop = _serializedLoop != null ? _serializedLoop.intValue : (int)LoopMode.None;

            EditorGUI.BeginChangeCheck();
            _serializedObject.Update();

            EditorGUILayout.PropertyField(_serializedProperty, _titleContent, true);
            if (_serializedLoop != null && (LoopMode)_serializedLoop.intValue == LoopMode.Passive)
            {
                EditorUtility.DisplayDialog(
                    Language_Editor.Str_Failed,
                    Language_Editor.INVALID_BEHAVIOUR_LOOP_MODE,
                    Language_Editor.Str_Cancel
                );
                _serializedLoop.intValue = originLoop;
            }

            _serializedObject.ApplyModifiedProperties();

            if (_curve != null)
            {
                EditorGUILayout.Space();
                EditorGUILayout.CurveField(_curve);
            }
            if (!string.IsNullOrEmpty(_dataBehaviour.CurveName))
                if (GUILayout.Button(Language_Editor.Str_Curve_Edit))
                    CurveWindow.Open(_dataBehaviour.CurveName);

            bool isClose = false;
            EditorGUILayout.Space();
            if (GUILayout.Button(Language_Editor.Str_Remove))
                if (EditorUtility.DisplayDialog(
                        Language_Editor.Str_Remove,
                        string.Format(Language_Editor.Str_ConfirmRemove,
                            BehaviourPopup.GetDataBehaviourDesc(_dataBehaviour.GetType())),
                        Language_Editor.Str_Remove,
                        Language_Editor.Str_Cancel))
                {
                    _onBehaviourRemoved?.Invoke(_dataBehaviour);
                    isClose = true;
                }

            if (EditorGUI.EndChangeCheck() || _isDirty)
            {
                if (!string.Equals(_curCurveName, _dataBehaviour.CurveName))
                    LoadCurve(_dataBehaviour.CurveName);

                Repaint();
                if (_isDirty)
                    _isDirty = false;
                else
                    _onDataBehaviourChanged?.Invoke(_dataBehaviour);
            }

            if (isClose)
                CloseWindow();
        }
    }
}