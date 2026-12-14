using UnityEngine;
using System.Collections.Generic;
using UnityEditor.IMGUI.Controls;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public class ScrollView
    {
        private string _searchStr = string.Empty;
        private IScrollViewItemInfo _curItem = null;
        private static Rect _rectItem = Rect.zero;
        private static Rect _rectContent = Rect.zero;
        private static Rect _rectSearch = Rect.zero;
        private readonly List<ScrollViewItem> _items = new List<ScrollViewItem>();
        private const string _searchFocus = "Focuse_Search";

        public void DrawScrollView(ScrollViewParams scrollViewParams)
        {
            CheckItemSize(scrollViewParams);

            float xContent = 0f;
            float yContent = 0f;
            float widthContent = scrollViewParams.ItemSize.x;

            if (scrollViewParams.AllowSearch)
            {
                GUI.SetNextControlName(_searchFocus);
                _rectSearch.x = scrollViewParams.Viewport.x + 10f;
                _rectSearch.y = scrollViewParams.Viewport.y + 5f;
                _rectSearch.width = widthContent;
                _rectSearch.height = 25f;
                _searchStr = _searchField.OnToolbarGUI(_rectSearch, _searchStr);
                scrollViewParams.Search(_searchStr);

                Event current = Event.current;
                if ((current.type == EventType.MouseDown && !_rectSearch.Contains(current.mousePosition)) ||
                    (current.type == EventType.KeyUp && current.keyCode == KeyCode.Return))
                {
                    GUIUtility.keyboardControl = 0;
                }

                scrollViewParams.Viewport.y += 30f;
            }

            int count = (scrollViewParams != null && scrollViewParams.Displays != null) ? scrollViewParams.Displays.Count : 0;

            float heightContent = count * scrollViewParams.ItemSize.y + (count - 1) * scrollViewParams.Space;

            _rectContent.x = xContent;
            _rectContent.y = yContent;
            _rectContent.width = widthContent;
            _rectContent.height = heightContent;

            scrollViewParams.ScrollPosition = GUI.BeginScrollView(scrollViewParams.Viewport, scrollViewParams.ScrollPosition, _rectContent,
                                scrollViewParams.AlwaysShowHorizontal, scrollViewParams.AlwaysShowVertical);
            for (int i = 0; i < count; i++)
            {
                var itemInfo = scrollViewParams.Displays[i];
                ScrollViewItem item;
                if (i >= _items.Count)
                {
                    item = GetItem(i, scrollViewParams.ItemParams);
                    _items.Add(item);
                }
                else
                {
                    item = _items[i];
                }

                _rectItem.x = xContent;
                _rectItem.y = yContent + i * (scrollViewParams.ItemSize.y + scrollViewParams.Space);
                _rectItem.width = widthContent;
                _rectItem.height = scrollViewParams.ItemSize.y;

                // item.Refresh(i, itemInfo);
                item.Refresh(itemInfo);
                // item.RefreshSelect(mCurrentSelectIndex);
                item.RefreshSelect(_curItem);
                item.Draw(ref _rectItem);
            }

            if (scrollViewParams.WaitDeleteIndex >= 0)
            {
                scrollViewParams.ItemParams.onScrollViewItemClicked?.Invoke(-1);
                OnItemClicked(-1);
                scrollViewParams.WaitDeleteIndex = -1;
            }
            GUI.EndScrollView();
        }

        private SearchField _searchField = new SearchField();
        public void Init()
        {
        }

        public void Clear()
        {
            foreach (var item in _items)
            {
                Pool.Instance.Recycle(item);
            }
            _items.Clear();

            _searchStr = string.Empty;
            _curItem = null;
        }

        private static void CheckItemSize(ScrollViewParams scrollViewParams)
        {
            float x = scrollViewParams.ItemSize.x;
            float y = scrollViewParams.ItemSize.y;
            if (x <= 0 || y <= 0)
            {
                scrollViewParams.ItemSize.x = Mathf.Max(x, scrollViewParams.Viewport.width - 15f);
                scrollViewParams.ItemSize.y = Mathf.Max(y, 30f);
            }
        }

        public void OnItemClicked(int index)
        {
            bool match = false;
            foreach (var info in _items)
            {
                if (info.Match(index))
                {
                    _curItem = info.ItemInfo;
                    match = true;
                    break;
                }
            }
            if (!match) { _curItem = null; }
        }

        private ScrollViewItem GetItem(int Index, ScrollViewItemParams scrollViewItemParams)
        {
            ScrollViewItem item = Pool.Instance.Get<ScrollViewItem>();
            item.Init(Index, scrollViewItemParams, OnItemClicked);
            return item;
        }
    }
}