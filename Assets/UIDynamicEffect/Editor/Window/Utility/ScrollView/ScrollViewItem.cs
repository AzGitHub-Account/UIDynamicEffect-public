using System;
using UnityEditor;
using UnityEngine;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public abstract class IScrollViewItemInfo
    {
        public virtual string Title
        {
            get { return string.Empty; }
            set { Lower = value; }
        }

        private string _lower = string.Empty;
        public virtual string Lower
        {
            get
            {
                if (string.IsNullOrEmpty(_lower) && !string.IsNullOrEmpty(Title))
                {
                    _lower = Title.ToLower();
                }
                return _lower;
            }
            private set
            {
                _lower = !string.IsNullOrEmpty(value) ? value.ToLower() : string.Empty;
            }
        }

        public bool Equals(string t)
        {
            return string.Equals(t, Title, StringComparison.OrdinalIgnoreCase);
        }
    }

    public class ScrollViewItem : IPoolElement
    {
        public IScrollViewItemInfo ItemInfo => _itemInfo;

        private int _index = -1;
        private bool _isSelect = false;
        private IScrollViewItemInfo _itemInfo;
        private ScrollViewItemParams _scrollViewItemParams;
        private Delegates.ScrollViewItemClickedHandler _onScrollViewItemClicked;
        private Delegates.ScrollViewItemClickedHandler _onScrollViewItemSelectClicked;
        private EditorDelegate.OnScrollViewItemMenuOperation _onScrollViewItemDel;
        private EditorDelegate.OnScrollViewItemMenuOperation_int_string _onScrollViewItemAdd;

        public ScrollViewItem() { }

        public void Init(int Index, ScrollViewItemParams scrollViewItemParams = null,
            Delegates.ScrollViewItemClickedHandler onSelectClicked = null)
        {
            _index = Index;

            if (scrollViewItemParams == null)
            {
                if (_scrollViewItemParams == null)
                {
                    _scrollViewItemParams = new ScrollViewItemParams();
                }
                // return;
            }
            else
            {
                _scrollViewItemParams = scrollViewItemParams;
            }

            RegisterClick(_scrollViewItemParams.onScrollViewItemClicked, onSelectClicked);
            RegisterClickEvent(_scrollViewItemParams);
        }

        public void RegisterClick(Delegates.ScrollViewItemClickedHandler onScrollViewItemClicked = null,
            Delegates.ScrollViewItemClickedHandler onSelectClicked = null)
        {
            if (onScrollViewItemClicked != null)
            {
                if (_onScrollViewItemClicked != null)
                {
                    Log.Warn("ScrollView Item, duplicate click event registration.");
                }

                _onScrollViewItemClicked = onScrollViewItemClicked;
            }

            if (onSelectClicked != null)
            {
                _onScrollViewItemSelectClicked = onSelectClicked;
            }
        }

        public void RegisterClickEvent(ScrollViewItemParams scrollViewItemParams)
        {
            _onScrollViewItemAdd = scrollViewItemParams.onScrollViewItemAdd;
            _onScrollViewItemDel = scrollViewItemParams.onScrollViewItemDel;
        }

        private void CallClicked(int index = -1)
        {
            index = index > 0 ? index : _index;
            _onScrollViewItemSelectClicked?.Invoke(index);
            _onScrollViewItemClicked?.Invoke(index);
        }

        public void Refresh(int index, IScrollViewItemInfo itemInfo)
        {
            _index = index;
            _itemInfo = itemInfo;
        }

        public void Refresh(IScrollViewItemInfo itemInfo)
        {
            _itemInfo = itemInfo;
        }

        private const string _renameFocus = "ScrollView_Item_Rename";
        private static Rect _rect = new Rect();
        public void Draw(ref Rect rect)
        {
            Event currentEvent = Event.current;
            // GUI.Box(rect, mItemInfo.title);
            Color oColor = GUI.color;
            GUI.color = _isSelect ? Color.blue : Color.white;
            GUI.Box(rect, "");
            GUI.color = oColor;

            _rect.x = rect.x;
            _rect.y = rect.y;
            _rect.width = rect.width;
            _rect.height = rect.height;
            // GUI.color = Color.black;
            if (_isRename)
            {
                GUI.SetNextControlName(_renameFocus);
                _newName = GUI.TextField(_rect, _newName);
                if (!GUI.GetNameOfFocusedControl().Equals(_renameFocus))
                {
                    GUI.FocusControl(_renameFocus);
                }

                if (currentEvent.keyCode == KeyCode.Return ||
                    currentEvent.keyCode == KeyCode.KeypadEnter)
                {
                    _isRename = false;
                    _itemInfo.Title = _newName;
                    _newName = string.Empty;
                }
                else
                {
                    if ((currentEvent.type == EventType.MouseDown &&
                        currentEvent.button == 0 &&
                        !rect.Contains(currentEvent.mousePosition))
                        || currentEvent.keyCode == KeyCode.Escape)
                    {
                        _isRename = false;
                        _newName = string.Empty;
                    }
                }
            }
            else
            {
                GUI.Label(_rect, _itemInfo.Title);
            }
            // GUI.color = oColor;

            if (rect.Contains(currentEvent.mousePosition))
            {
                if (currentEvent.type == EventType.MouseDown && currentEvent.button == 0)
                {
                    CallClicked();
                }
                else if (currentEvent.type == EventType.ContextClick)
                {
                    if (_scrollViewItemParams.AllowRightMouseMenu)
                    {
                        ShowContextClickMenu();
                    }
                }
            }
        }

        private static string _newName = string.Empty;
        private bool _isRename = false;
        private static readonly GUIContent ContentLabel_Add = new GUIContent(Language_Editor.Str_Add);
        private static readonly GUIContent ContentLabel_Delete = new GUIContent(Language_Editor.Str_Remove);
        private static readonly GUIContent ContentLabel_Rename = new GUIContent(Language_Editor.Str_Rename);
        private void ShowContextClickMenu()
        {
            GenericMenu menu = new GenericMenu();

            if (_scrollViewItemParams.AllowAddElement)
            {
                menu.AddItem(ContentLabel_Add, false, () =>
                {
                    _onScrollViewItemAdd?.Invoke(_index, _newName);
                    CallClicked(_index);
                });
            }

            if (_scrollViewItemParams.AllowDeleteElement)
            {
                menu.AddItem(ContentLabel_Delete, false, () =>
                {
                    if (EditorUtility.DisplayDialog(
                        Language_Editor.Str_Remove,
                        string.Format(Language_Editor.Str_ConfirmDelete, _itemInfo.Title),
                        Language_Editor.Str_Remove,
                        Language_Editor.Str_Cancel))
                    { _onScrollViewItemDel?.Invoke(_index); }
                });
            }

            if (_scrollViewItemParams.AllowRename)
            {
                menu.AddItem(ContentLabel_Rename, false, () =>
                {
                    _newName = _itemInfo.Title;
                    _isRename = true;
                });
            }

            menu.ShowAsContext();
        }

        public void RefreshSelect(int curSelect)
        {
            bool isSelect = curSelect == _index;
            if (_isSelect != isSelect)
            {
                _isSelect = isSelect;
            }
        }

        public void RefreshSelect(IScrollViewItemInfo select)
        {
            // bool isSelect = select != null && Equals(select);
            bool isSelect = select != null && _itemInfo.Equals(select);
            if (_isSelect != isSelect)
            {
                _isSelect = isSelect;
            }
        }

        public bool Match(int ID)
        {
            return _index == ID;
        }

        public void Click()
        {
            _onScrollViewItemClicked?.Invoke(_index);
        }

        public void Recycle()
        {
            Clear();
        }

        public void Clear()
        {
            _index = -1;
            _itemInfo = null;
            _isSelect = false;
            _onScrollViewItemSelectClicked = null;
            _onScrollViewItemClicked = null;
        }
    }
}