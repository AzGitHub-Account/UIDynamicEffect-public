using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public class DrawPrefabList
    {
        public bool IsExpand = false;

        private Rect _rect = Rect.zero;
        private Vector2 _lineStart = Vector2.zero;
        private Vector2 _lineEnd = Vector2.zero;
        private static GUIStyle _titleStyle = new GUIStyle();
        private static readonly float _spacingUnit = ConstEditor.Params.CONST_SPACING_UNIT;
        private static readonly float _spacing2p5 = _spacingUnit * 2.5f;
        private static readonly float _spacing4p5 = _spacingUnit * 4.5f;
        private static readonly float _titleHeight = _spacingUnit * 3f;
        private readonly ScrollViewParams _scrollViewParams = new ScrollViewParams();
        private readonly ScrollView _scrollView = new ScrollView();
        private readonly Dictionary<string, PrefabInfo> _prefabInfos = new Dictionary<string, PrefabInfo>();
        /// <summary>
        /// 预制体路径
        /// </summary>
        private static readonly string[] _prefabPaths = new string[]
        {
            ConstEditor.Path.PATH_PREFAB_ROOT,
        };

        public void Init()
        {
            IsExpand = false;

            _titleStyle.alignment = TextAnchor.MiddleCenter;

            _scrollViewParams.AllowSearch = true;
            _scrollViewParams.AlwaysShowVertical = true;

            ScrollViewItemParams itemParams = new ScrollViewItemParams()
            {
                AllowAddElement = false,
                AllowDeleteElement = false,
                AllowRightMouseMenu = false,
                onScrollViewItemClicked = OnPrefabSelect,
            };
            _scrollViewParams.ItemParams = itemParams;

            _scrollView.Init();

            LoadAllPrefabInfos(true);
        }

        public void Clear()
        {
            // mScrollViewParams.ItemInfos.Clear();
            _scrollViewParams.Clear();

            ClearPrefabInfo();
            _scrollView.Clear();
        }

        private void ClearPrefabInfo()
        {
            foreach (var info in _prefabInfos)
            {
                var itemInfo = info.Value;
                Pool.Instance.Recycle(itemInfo);
            }
            _prefabInfos.Clear();
        }

        /// <summary>
        /// 绘制可用预制体列表
        /// </summary>
        /// <param name="inRect"></param>
        public void DrawPrefabListArea(in Rect inRect)
        {
            float inRectX = inRect.x;
            float inRectY = inRect.y;
            float inRectWidth = inRect.width;
            float inRectHeight = inRect.height;

            // 展开/收起 预制体列表 按钮
            float buttonX = inRectX + inRectWidth - _spacingUnit * 3.5f;
            float buttonY = inRectY + inRectHeight * 0.5f;
            _rect = new Rect(buttonX, buttonY, _spacing2p5, _spacing2p5);
            Event currentEvent = Event.current;
            if (GUI.Button(_rect, IsExpand ? ">" : "<") ||
                (currentEvent.type == EventType.KeyUp && currentEvent.keyCode == (IsExpand ? KeyCode.Period : KeyCode.Comma)))
                IsExpand = !IsExpand;

            // 分割线
            float linex = inRectX + inRectWidth - _spacingUnit * 0.5f;
            _lineStart = new Vector2(linex, inRectY);
            _lineEnd = new Vector2(linex, inRectY + inRectHeight);
            if (IsExpand)
            {
                Utility.DrawDottedLine(_lineStart, _lineEnd, Color.gray, _spacing2p5, _spacingUnit * 0.5f);
                return;
            }
            else
                Utility.DrawLine(_lineStart, _lineEnd, Color.black);

            // 预制体模块标题
            _rect = new Rect(inRectX, inRectY, inRectWidth - _spacing4p5, _titleHeight);
            GUI.Label(_rect, Language_Editor.Str_CanUsed_Prefab, _titleStyle);

            // 绘制可选预制体列表
            float y = inRectY + _titleHeight + _spacingUnit;
            _rect = new Rect(inRectX, y, inRectWidth - _spacing4p5, inRectHeight - y);
            _scrollViewParams.Viewport = _rect;
            _scrollView.DrawScrollView(_scrollViewParams);
        }

        private void OnPrefabSelect(int Index)
        {
            // if (mScrollViewParams.ItemInfos[Index] is PrefabInfo prefabInfo)
            if (_scrollViewParams.Displays[Index] is PrefabInfo prefabInfo)
            {
                EventDispatcher.Instance.Publish(EventID.PrefabInfoChange, prefabInfo);
                IsExpand = true;
            }
        }

        private void LoadAllPrefabInfos(bool isForce)
        {
            if (_prefabInfos.Count > 0 && !isForce) return;

            ClearPrefabInfo();
            string[] guids = AssetDatabase.FindAssets("t:Prefab", _prefabPaths);
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (_prefabInfos.ContainsKey(guid))
                {
                    Log.Err(string.Format(Language_Editor.Str_Format_Already_Loaded, path));
                    continue;
                }
                GameObject Asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);

                PrefabInfo prefabInfo = Pool.Instance.Get<PrefabInfo>();
                prefabInfo.GUID = guid;
                prefabInfo.Name = Asset.name;
                prefabInfo.Path = path;
                prefabInfo.Asset = Asset;

                _prefabInfos.Add(guid, prefabInfo);
                // itemInfos.Add(prefabInfo);
                _scrollViewParams.Add(prefabInfo);
            }
        }
    }
}