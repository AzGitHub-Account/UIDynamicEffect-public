using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using UIDynamicEffect.Runtime;

namespace UIDynamicEffect.Editor
{
    public class UIDynamicEffectWindow : EditorWindow
    {
        private static EditorWindow window;

        [MenuItem("动效编辑器/打开动效编辑器 &d", false, 1000)]
        public static void Open()
        {
            if (window == null)
            {
                window = GetWindow<UIDynamicEffectWindow>();
                window.titleContent = new GUIContent(Language_Editor.WindowName);
                window.minSize = new Vector2(300, 200);
            }
            window.Show();
        }

        private ISubscriptionToken _onPrefabSelectToken;
        private ISubscriptionToken _onConfigSaveToken;
        private ISubscriptionToken _onMemberSelectToken;
        private ISubscriptionToken _onEditorUpdateToken;
        private ISubscriptionToken _onEditorMemberPlayStateChangeToken;
        private ISubscriptionToken _onDataMemberChangeToken;

        private DrawPrefabList _drawPrefabList;
        private DrawEntity _drawEntity;
        private DrawMember _drawMember;
        private DrawTimeBar _drawTimeBar;
        private DrawComponent _drawComponent;

        private bool _dataDirty = false;
        private float _lastTime = 0f;
        private Transform _root;
        private Vector2 _cacheSize = Vector2.zero;
        private Rect _rect = Rect.zero;
        private Rect _drawRect = Rect.zero;
        private PrefabInfo _curPrefabInfo;
        private DataEntity _curDataEntity;
        private DataMember _curDataMember;
        private Delegates.UpdateHandler _onManagerUpdate_dt;

        private int _curRunID = Const.INVALID_RUNTIME_ID;

        void OnEnable()
        {
            CheckRootTransform();
            InitTempVariable();
            _onManagerUpdate_dt += Manager.Instance.Update;

            RegisterEvents();
            InitDraw();
        }

        void OnDisable()
        {
            Manager.Instance.LogAllInfo();

            ClearDraw();
            UnRegisterEvents();

            if (_root != null)
            {
                GameObject.DestroyImmediate(_root.gameObject);
                _root = null;
            }

            _onManagerUpdate_dt = null;
            Manager.Instance.Destroy();
            InitTempVariable();
            {
                // Log
                Manager.Instance.LogAllInfo();
                Pool.Instance.LogPool();
                FindTool.LogFindInfo();
                ConfigCache.Instance.LogAllInfo();
            }
            if (!Application.isPlaying)
            {
                FindTool.Clear();
                Pool.Instance.ClearAll();
                ConfigCache.Instance.Clear();
            }
        }

        void InitDraw()
        {
            _drawPrefabList = new DrawPrefabList();
            _drawEntity = new DrawEntity();
            _drawMember = new DrawMember();
            _drawTimeBar = new DrawTimeBar();
            _drawComponent = new DrawComponent();

            _drawPrefabList.Init();
            _drawEntity.Init();
            _drawMember.Init();
            _drawTimeBar.Init();
            _drawComponent.Init();
        }

        void ClearDraw()
        {
            _drawComponent.Clear();
            _drawTimeBar.Clear();
            _drawMember.Clear();
            _drawEntity.Clear();
            _drawPrefabList.Clear();

            _drawComponent = null;
            _drawTimeBar = null;
            _drawMember = null;
            _drawEntity = null;
            _drawPrefabList = null;
        }

        bool _isRegistered = false;
        void RegisterEvents()
        {
            if (_isRegistered) { return; }
            _isRegistered = true;

            _onPrefabSelectToken = EventDispatcher.Instance.Subscribe<PrefabInfo>(EventID.PrefabInfoChange, OnPrefabSelect, this);
            _onConfigSaveToken = EventDispatcher.Instance.Subscribe(EventID.EntityConfigSave, OnConfigSave, this);
            _onMemberSelectToken = EventDispatcher.Instance.Subscribe<DataMember>(EventID.OnMemberChange, OnMemberSelect, this);
            _onEditorUpdateToken = EventDispatcher.Instance.Subscribe<float>(EventID.EditorUpdate, EditorUpdate, this);
            _onEditorMemberPlayStateChangeToken = EventDispatcher.Instance.Subscribe<EditorRunState>(EventID.EditorMemberPlayStateChange, OnPlayStateChange, this);
            _onDataMemberChangeToken = EventDispatcher.Instance.Subscribe(EventID.DataMemberChange, OnDataMemberChanged, this);
        }

        void UnRegisterEvents()
        {
            if (!_isRegistered) { return; }
            _isRegistered = false;

            EventDispatcher.Instance.Unsubscribe(_onDataMemberChangeToken);
            EventDispatcher.Instance.Unsubscribe(_onEditorMemberPlayStateChangeToken);
            EventDispatcher.Instance.Unsubscribe(_onEditorUpdateToken);
            EventDispatcher.Instance.Unsubscribe(_onMemberSelectToken);
            EventDispatcher.Instance.Unsubscribe(_onConfigSaveToken);
            EventDispatcher.Instance.Unsubscribe(_onPrefabSelectToken);
            _onPrefabSelectToken = null;
            _onConfigSaveToken = null;
            _onMemberSelectToken = null;
            _onEditorUpdateToken = null;
            _onEditorMemberPlayStateChangeToken = null;
            _onDataMemberChangeToken = null;

            EventDispatcher.Instance.UnsubscribeAll(this);
        }

        private void InitTempVariable()
        {
            _rect = Rect.zero;
            _drawRect = Rect.zero;

            _dataDirty = false;
            _curDataEntity = null;
            _curDataMember = null;
            _curPrefabInfo = null;
        }

        private bool IsEntityValid => _curRunID != Const.INVALID_RUNTIME_ID && _curDataMember != null;
        void EditorUpdate(float playTime)
        {
            if (IsEntityValid)
                if (_onManagerUpdate_dt != null)
                {
                    float deltaTime = playTime - _lastTime;
                    _lastTime = playTime;
                    _onManagerUpdate_dt?.Invoke(deltaTime);
                }

            Repaint();
            SceneView.RepaintAll();
        }

        private void CheckDataDirty()
        {
            if (!_dataDirty) { return; }
            if (_curPrefabInfo == null || _curPrefabInfo.GO == null)
            {
                Log.Warn("[UIDynamicEffectWindow] data dirty but no prefab selected, skip reload.");
                return;
            }
            Manager.Instance.Unload(_curRunID);
            _curRunID = Manager.Instance.Load(_curPrefabInfo.GO, _curDataEntity);
            _dataDirty = false;
        }

        private void OnPlayStateChange(EditorRunState state)
        {
            if (!IsEntityValid) return;
            switch (state)
            {
                case EditorRunState.Play:
                    CheckDataDirty();
                    Manager.Instance.ResetTime(_curRunID, _curDataMember.Name);
                    Manager.Instance.Play(_curRunID, _curDataMember.Name);
                    return;
                case EditorRunState.Pause:
                    Manager.Instance.Pause(_curRunID, _curDataMember.Name);
                    return;
                case EditorRunState.Resume:
                    Manager.Instance.Resume(_curRunID, _curDataMember.Name);
                    return;
                case EditorRunState.Stop:
                    Manager.Instance.Stop(_curRunID, _curDataMember.Name);
                    return;
            }
        }

        private void OnGUI()
        {
            Vector2 size = window.position.size;
            if (size != _cacheSize)
            {
                _cacheSize = size;
                _rect = new Rect(Vector2.zero, size);
            }

            // 预制体列表区域
            UpdatePrefabListArea();
            _drawPrefabList.DrawPrefabListArea(in _drawRect);

            if (_curPrefabInfo == null) return;

            // Entity
            UpdateEntityArea();
            _drawEntity.Draw(in _drawRect, _curPrefabInfo);

            // Member
            UpdateMemberArea();
            _drawMember.DrawMemberArea(in _drawRect, _curDataEntity.DataMembers);

            // time bar.
            if (_curDataMember == null) return;

            UpdateTimeBarArea();
            _drawTimeBar.DrawTimeBarArea(in _drawRect);

            // Components
            UpdateComponentArea();
            _drawComponent.DrawComponentsArea(in _drawRect, _drawTimeBar.PlayTime);

        }

        private void OnPrefabSelect(PrefabInfo prefabInfo)
        {
            if (prefabInfo == _curPrefabInfo)
                return;

            GameObjectActive(_curPrefabInfo, false);

            if (_curRunID != Const.INVALID_RUNTIME_ID)
                Manager.Instance.Unload(_curRunID);

            _curDataMember = null;
            _curPrefabInfo = prefabInfo;
            string path = ConfigLoad.GetConfigPath(_curPrefabInfo.Name, CacheType.Config);
            // string path = ConfigLoad.GetRelativePath(_curPrefabInfo.Name, CacheType.Config);
            _curDataEntity = ConfigLoad.LoadDataSync<DataEntity>(path);
            if (_curDataEntity == null) _curDataEntity = new DataEntityNormal();
            DataValidation.FilterValidData(_curDataEntity);

            GameObjectActive(_curPrefabInfo, true);

            _curRunID = Manager.Instance.Load(_curPrefabInfo.GO, _curDataEntity);

            _drawMember.SetDirty();
        }

        private void GameObjectActive(PrefabInfo prefabInfo, bool active)
        {
            if (prefabInfo == null) return;

            GameObject GO = prefabInfo.GO;
            if (GO == null)
            {
                if (!active) return;

                CheckRootTransform();
                prefabInfo.Load(_root);
                GO = prefabInfo.GO;
            }
            if (GO != null) GO.SetActive(active);
        }

        private void CheckRootTransform()
        {
            if (_root == null)
            {
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(ConstEditor.Path.PATH_UIROOT);
                GameObject root = go != null ? Instantiate(go) : null;
                if (root)
                    _root = root.transform;
            }
        }

        private void OnMemberSelect(DataMember dataMember)
        {
            _drawTimeBar.Stop();

            _curDataMember = dataMember;
            _drawTimeBar.RefreshMember(dataMember);

            Transform curPrefabRoot = (_curPrefabInfo != null && _curPrefabInfo.GO != null) ? _curPrefabInfo.GO.transform : null;
            _drawComponent.RefreshComponents(dataMember != null ? dataMember.DataComponents : null, curPrefabRoot);
        }

        private void OnDataMemberChanged()
        {
            _dataDirty = true;
            _drawMember.CollectInfo();
        }

        private void OnConfigSave()
        {
            string name = _curPrefabInfo.Name;
            name = ConfigCache.GetName(name);
            if (string.IsNullOrEmpty(name))
            {
                Log.Err("[UIDynamicEffect.Window] Save: 名称为空!");
                return;
            }
            if (ConfigLoad.SaveConfig(name, _curDataEntity))
            {
                string path = Path.Combine(ConstPath.PATH_CONFIG_FILE_ROOT, name + ConstPath.CONFIG_FILE_SUFFIX);
                path = LoadPath.GetUrl(path);
                EditorUtility.DisplayDialog(Language_Editor.Str_Save, Language_Editor.Str_Save_Success + path, Language_Editor.Str_Confirm);
                Log.Normal(path);
            }
            AssetDatabase.Refresh();
        }

        private static readonly Vector2 _prefabListWidthExpand = new Vector2(3f * _spacingUnit, 25f * _spacingUnit);
        private const float _spacingUnit = ConstEditor.Params.CONST_SPACING_UNIT;
        private const float _spacingTenfold = ConstEditor.Params.CONST_SPACING_TENFOLD;
        private float _entityAreaWidth = 0f;
        private float _prefabListAreaWidth = 0f;
        private bool _prefabListIsExpand => _drawPrefabList.IsExpand;
        private void UpdatePrefabListArea()
        {
            _prefabListAreaWidth = _prefabListIsExpand ?
                _prefabListWidthExpand.x :
                _prefabListWidthExpand.y;

            _drawRect = new Rect(
                _rect.x + _spacingUnit,
                _rect.y + _spacingUnit,
                _prefabListAreaWidth,
                Mathf.Max(_rect.height - _spacingUnit * 2f, 0f)
            );
        }

        private void UpdateEntityArea()
        {
            _entityAreaWidth = _spacingTenfold * 2f;
            _drawRect = new Rect(
                _rect.x + _prefabListAreaWidth + _spacingUnit * 2f,
                _rect.y + _spacingUnit,
                _entityAreaWidth,
                Mathf.Max(_rect.height - _spacingUnit * 4f, 0f)
            );
        }

        private void UpdateMemberArea()
        {
            _drawRect = new Rect(
                _rect.x + _prefabListAreaWidth + _spacingUnit * 2f,
                _rect.y + _spacingTenfold * 2.4f,
                _entityAreaWidth,
                Mathf.Max(_rect.height - _spacingTenfold * 2.6f, 0f)
            );
        }

        private void UpdateTimeBarArea()
        {
            float x = _rect.x + _prefabListAreaWidth + _entityAreaWidth + _spacingUnit * 4f;
            _drawRect = new Rect(
                x,
                _rect.y + _spacingUnit,
                Mathf.Max(_spacingTenfold * 5f, _rect.width - x - _spacingUnit * 2f),
                _spacingTenfold * 1.6f
            );
        }

        private void UpdateComponentArea()
        {
            float x = _rect.x + _prefabListAreaWidth + _entityAreaWidth + _spacingUnit * 4f;
            _drawRect = new Rect(
                x,
                _rect.y + _spacingTenfold * 1.8f,
                Mathf.Max(_spacingTenfold * 5f, _rect.width - x - _spacingUnit * 2f),
                Mathf.Max(_spacingTenfold * 2f, _rect.height - _spacingTenfold * 2f)
            );
        }
    }
}