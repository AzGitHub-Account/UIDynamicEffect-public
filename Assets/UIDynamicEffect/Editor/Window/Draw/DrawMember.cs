using System.Collections.Generic;
using UnityEngine;
using UIDynamicEffect.Runtime;

namespace UIDynamicEffect.Editor
{
    public class DrawMember
    {
        private const string _renameFocus = "Focuse_Member_Add_Name";
        private bool _isDirty = true;
        private MemberItemInfo _curMemberItemInfo = null;
        private ScrollView _scrollView = new ScrollView();
        private ScrollViewParams _scrollViewParams = new ScrollViewParams();
        private string _addName = string.Empty;
        private bool _isAdd = false;
        private List<DataMember> _dataMembers;
        private static readonly float _spacingUnit = ConstEditor.Params.CONST_SPACING_UNIT;
        private static readonly float _spacingHalf = _spacingUnit * 0.5f;
        private static readonly float _spacing2 = _spacingUnit * 2f;
        public void Init()
        {
            ScrollViewItemParams scrollViewItemParams = new ScrollViewItemParams()
            {
                AllowRename = true,
                onScrollViewItemClicked = OnMemberClicked,
                onScrollViewItemAdd = OnScrollViewItemAdd,
                onScrollViewItemDel = OnScrollViewItemDel,
            };
            _scrollViewParams.ItemParams = scrollViewItemParams;
            _scrollViewParams.AlwaysShowVertical = true;
            _scrollViewParams.AllowSearch = true;

            _isDirty = true;
        }

        public void SetDirty()
        {
            _isDirty = true;
        }

        public void Clear()
        {
            _curMemberItemInfo = null;

            _scrollView.Clear();
        }

        public void DrawMemberArea(in Rect rect, List<DataMember> dataMembers)
        {
            CheckMemberItemInfos(dataMembers);

            float x = rect.x;
            float y = rect.y;
            float width = rect.width;
            float height = rect.height;

            // 标题
            GUI.Box(new Rect(
                x + _spacingHalf,
                y + _spacing2,
                width - _spacing2,
                _spacing2),
                Language_Editor.Str_Member_Info);

            // 绘制可选成员列表区域
            Rect r = new Rect(
                x + _spacingHalf,
                y + _spacingUnit * 6f,
                width - _spacing2,
                Mathf.Max(height - _spacingUnit * 10f, 0f));
            GUI.Box(r, string.Empty);
            _scrollViewParams.Viewport = r;
            _scrollView.DrawScrollView(_scrollViewParams);

            float _h = Mathf.Max(height - _spacingUnit * 10f, 0f) + _spacingUnit * 7f;
            if (_isAdd)
            {
                // 添加新成员
                GUI.SetNextControlName(_renameFocus);
                _addName = GUI.TextField(
                    new Rect(
                        x + _spacingHalf,
                        y + _h,
                        width - _spacingUnit * 5f,
                        _spacingUnit * 3f),
                    _addName);
                if (!GUI.GetNameOfFocusedControl().Equals(_renameFocus))
                    GUI.FocusControl(_renameFocus);

                r = new Rect(
                    x + width - _spacingUnit * 4f,
                    y + _h,
                    _spacingUnit * 3f,
                    _spacingUnit * 3f);
                Event current = Event.current;
                if ((current.keyCode == KeyCode.Return) || GUI.Button(r, "+"))
                {
                    _isAdd = false;
                    OnScrollViewItemAdd(_dataMembers.Count, _addName);
                }
                else
                {
                    Event e = Event.current;
                    if ((e.type == EventType.MouseDown && e.button == 0 && !r.Contains(e.mousePosition))
                        || e.keyCode == KeyCode.Escape)
                    { _isAdd = false; }
                }
            }
            else
                if (GUI.Button(
                    new Rect(
                        x + _spacingHalf,
                        y + _h,
                        width - _spacingUnit * 4f,
                        _spacingUnit * 3f),
                    Language_Editor.Str_Add))
                { _isAdd = true; }
        }

        public void CollectInfo()
        {
            if (_curMemberItemInfo != null)
                _curMemberItemInfo.CollectInfo();
        }

        public void OnMemberClicked(int Index)
        {
            if (Index >= _dataMembers.Count) return;

            if (_scrollViewParams.ItemInfos.Count > Index)
                if (Index >= 0) _curMemberItemInfo = (MemberItemInfo)_scrollViewParams.ItemInfos[Index];
                else _curMemberItemInfo = null;

            EventDispatcher.Instance.Publish(EventID.OnMemberChange, Index >= 0 ? _dataMembers[Index] : null);
        }

        public void OnScrollViewItemAdd(int Index, string name)
        {
            if (Index < 0 || Index > _dataMembers.Count) return;
            if (string.IsNullOrEmpty(name)) return;
            // check name duplicate;
            foreach (var dm in _dataMembers)
                if (dm != null && !string.IsNullOrEmpty(dm.Name) && dm.Name.Equals(name))
                {
                    UnityEditor.EditorUtility.DisplayDialog("Err", "已有同名成员存在!" + name, Language_Editor.Str_Confirm);
                    return;
                }

            DataMemberNormal dataMember = Pool.Instance.Get<DataMemberNormal>();
            dataMember.Name = name;
            _dataMembers.Insert(Index, dataMember);
            _scrollViewParams.Insert(Index, new MemberItemInfo(dataMember));
        }

        public void OnScrollViewItemDel(int index)
        {
            if (index >= _dataMembers.Count) return;
            DataMember dataMember = _dataMembers[index];
            _dataMembers.RemoveAt(index);
            _scrollViewParams.Delete(index);
            UnionFactory.RecycleDataMember(dataMember);
            // DataParseUtils.UnloadDataMember(dataMember);
        }

        private void CheckMemberItemInfos(List<DataMember> dataMembers)
        {
            if (!_isDirty) return;
            _dataMembers = dataMembers;
            _isDirty = false;
            _scrollViewParams.Clear();
            foreach (DataMember dataMember in dataMembers)
                _scrollViewParams.Add(new MemberItemInfo(dataMember));
        }
    }
}