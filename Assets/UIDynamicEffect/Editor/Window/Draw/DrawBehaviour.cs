using UnityEditor;
using UnityEngine;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public class DrawBehaviour
    {
        private BehaviourWindow _behaviourWindow;
        private EditorDelegate.OnBehaviourRemoved _onBehaviourRemoved;
        private EditorDelegate.OnDataBehaviourChanged _onDataBehaviourChanged;
        public void DrawBehavioursArea(in Rect rect, DrawBehaviourParams param)
        {
            float x = rect.x;
            float y = rect.y;
            float width = rect.width;
            float height = rect.height;

            Rect r = new Rect(x, y, width, param._ComponentInfo.Height);
            CheckMenu(in r, param);

            float startPos = param.TimeStartPos;
            float startY = param.AreaStartY;
            float bHeight = ConstEditor.Params.CONST_COMPONENT_HEIGHT;
            float minWidth = TimeTools.T2P(ConstEditor.Params.CONST_BEHAVIOUR_DRAW_TIME_MIN, 0, param.TotalPixel, param.TotalTime);
            var datas = param._ComponentInfo.DataBehaviours;
            for (int i = 0; i < datas.Count; i++)
            {
                var datalist = datas[i];
                for (int c = 0; c < datalist.Count; c++)
                {
                    var normal = datalist[c] as DataBehaviour;

                    float bX = TimeTools.T2P(normal.EnterTime, x, param.TotalPixel, param.TotalTime);
                    float bY = startY + i * ConstEditor.Params.CONST_COMPONENT_HEIGHT + (i + 1) * ConstEditor.Params.CONST_COMPONENT_INTERNAL_SPACE;
                    float bWidth = Mathf.Max(minWidth, TimeTools.T2P(normal.ExitTime, startPos, param.TotalPixel, param.TotalTime) - bX);
                    if (GUI.Button(new Rect(bX, bY, bWidth, bHeight), BehaviourPopup.GetDataBehaviourDesc(normal.GetType())))
                        _behaviourWindow.ShowData(normal, OnBehaviourRemoved, OnBehaviourChanged);
                }
            }
        }

        private void CheckMenu(in Rect rect, DrawBehaviourParams param)
        {
            Event current = Event.current;
            if (current.type == EventType.MouseDown && current.button == 1 && rect.Contains(current.mousePosition))
            {
                GenericMenu menu = new GenericMenu();

                string[] behaviourPopupNames = BehaviourPopup.PopupName;
                for (int i = 0; i < behaviourPopupNames.Length; i++)
                {
                    menu.AddItem(new GUIContent(behaviourPopupNames[i]), false, (userdata) =>
                    {
                        var user = (DrawBehaviourUserData)userdata;
                        var dataBehaviour = BehaviourPopup.GetDataBehaviour(user.Index);
                        dataBehaviour.EnterTime = TimeTools.P2T(user.Pos.x - user.Param.TimeStartPos, user.Param.TotalPixel, user.Param.TotalTime);
                        dataBehaviour.Duration = 3f;
                        user._ComponentInfo.AddDataBehaviour(dataBehaviour);
                        _behaviourWindow.ShowData(dataBehaviour, OnBehaviourRemoved, OnBehaviourChanged);
                    }, new DrawBehaviourUserData { Index = i, Pos = current.mousePosition, Param = param, _ComponentInfo = param._ComponentInfo });
                }

                menu.ShowAsContext();
            }
        }

        private void OnBehaviourRemoved(DataBehaviour normal)
        {
            _onBehaviourRemoved?.Invoke(normal);
        }

        private void OnBehaviourChanged(DataBehaviour normal)
        {
            _onDataBehaviourChanged?.Invoke(normal);
        }

        public void Init(EditorDelegate.OnBehaviourRemoved removed,
            EditorDelegate.OnDataBehaviourChanged onDataBehaviourChanged)
        {
            _onBehaviourRemoved = removed;
            _onDataBehaviourChanged = onDataBehaviourChanged;
            _behaviourWindow = EditorWindow.CreateInstance<BehaviourWindow>();
        }

        public void Clear()
        {
            _onDataBehaviourChanged = null;
            _onBehaviourRemoved = null;
            _behaviourWindow.CloseWindow();
            _behaviourWindow = null;
        }

        public struct DrawBehaviourUserData
        {
            public int Index;
            public Vector2 Pos;
            public DrawBehaviourParams Param;
            public ComponentInfo _ComponentInfo;
        }
    }

    public class DrawBehaviourParams
    {
        public float TotalPixel;
        public float TotalTime;
        public float TimeStartPos;
        public float AreaStartY;
        public ComponentInfo _ComponentInfo;

        public void Init() { }
        public void Clear() { }
    }
}