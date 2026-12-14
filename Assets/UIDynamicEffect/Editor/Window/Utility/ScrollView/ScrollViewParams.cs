using System;
using System.Collections.Generic;
using UnityEngine;
using UIDynamicEffect.Runtime;

namespace UIDynamicEffect.Editor
{
    public class ScrollViewParams
    {
        /// <summary>
        /// 可视区域
        /// </summary>
        public Rect Viewport = Rect.zero;
        /// <summary>
        /// 滑动进度
        /// </summary>
        public Vector2 ScrollPosition = Vector2.zero;
        /// <summary>
        /// 内容区域
        /// </summary>
        public Rect Content = Rect.zero;
        /// <summary>
        /// 是否始终显示底部滑动条
        /// </summary>
        public bool AlwaysShowHorizontal = false;
        /// <summary>
        /// 是否始终显示右侧滑动条
        /// </summary>
        public bool AlwaysShowVertical = false;
        /// <summary>
        /// 是否允许搜索
        /// </summary>
        public bool AllowSearch = false;
        /// <summary>
        /// 格子大小
        /// x: 宽
        /// y: 高
        /// </summary>
        public Vector2 ItemSize = Vector2.zero;
        /// <summary>
        /// 格子间距
        /// </summary>
        public float Space = 4f;
        public int WaitDeleteIndex = -1;

        public ScrollViewItemParams ItemParams;

        public readonly List<IScrollViewItemInfo> ItemInfos = new List<IScrollViewItemInfo>();
        public readonly List<IScrollViewItemInfo> Displays = new List<IScrollViewItemInfo>();

        public void Add(IScrollViewItemInfo info)
        {
            ItemInfos.Add(info);
            AddDisplay(info);
        }

        public void Insert(int index, IScrollViewItemInfo info)
        {
            ItemInfos.Insert(index, info);
            Search(_strSearch, true);
        }

        public void Delete(int index)
        {
            if (index < 0 || index >= Displays.Count) { return; }

            var info = Displays[index];
            ItemInfos.Remove(info);
            DelDisplay(info);
            WaitDeleteIndex = index;
        }

        private string _strSearch = string.Empty;
        private void AddDisplay(IScrollViewItemInfo info)
        {
            if (!AllowSearch || string.IsNullOrEmpty(_strSearch) || info.Lower.Contains(_strSearch))
            {
                Displays.Add(info);
            }
        }

        private void DelDisplay(IScrollViewItemInfo info)
        {
            if ((!AllowSearch || string.IsNullOrEmpty(_strSearch)) && info != null && Displays.Contains(info))
            {
                Displays.Remove(info);
            }
        }

        public bool Search(string filter, bool force = false)
        {
            if (!AllowSearch || (!force && string.Equals(filter, _strSearch, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            Displays.Clear();

            _strSearch = filter.ToLower();
            foreach (IScrollViewItemInfo info in ItemInfos)
            {
                AddDisplay(info);
            }
            return true;
        }

        public void Clear()
        {
            ItemInfos.Clear();
            Displays.Clear();
        }
    }

    public class ScrollViewItemParams
    {
        /// <summary>
        /// 左键点击
        /// </summary>
        public Delegates.ScrollViewItemClickedHandler onScrollViewItemClicked;
        public EditorDelegate.OnScrollViewItemMenuOperation_int_string onScrollViewItemAdd;
        public EditorDelegate.OnScrollViewItemMenuOperation onScrollViewItemDel;

        /// <summary>
        /// 是否允许增加子元素
        /// </summary>
        public bool AllowAddElement = true;
        // public bool AllowAddElement { get { return true; } }
        /// <summary>
        /// 是否允许删除子元素
        /// </summary>
        public bool AllowDeleteElement = true;
        /// <summary>
        /// 是否允许选中
        /// </summary>
        public bool AllowSelect = true;
        /// <summary>
        /// 是否允许右键菜单
        /// </summary>
        public bool AllowRightMouseMenu = true;
        /// <summary>
        /// 是否允许重命名
        /// </summary>
        public bool AllowRename = false;
    }
}