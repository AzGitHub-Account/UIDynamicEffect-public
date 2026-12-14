using UnityEngine;
using System.Collections.Generic;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public class ComponentInfo : IPoolElement
    {
        public GameObject Target;
        public List<List<DataBehaviour>> DataBehaviours => _dataBehaviours;
        public float Time => Mathf.Floor(_time / _unitSeconds + 1) * _unitSeconds;
        public string Path => _dataComponentNormal != null ? _dataComponentNormal.Path : string.Empty;
        public float Height
        {
            get
            {
                int c = Mathf.Max(1, Count);
                return c * _componentHeight + (c - 1) * _componentInternalSpace;
            }
        }

        private const float _unitSeconds = ConstEditor.Params.CONST_UNIT_TIME;
        private const float _componentHeight = ConstEditor.Params.CONST_COMPONENT_HEIGHT;
        private const float _componentInternalSpace = ConstEditor.Params.CONST_COMPONENT_INTERNAL_SPACE;
        private const float _behaviourTimeMin = ConstEditor.Params.CONST_BEHAVIOUR_DRAW_TIME_MIN;
        private static Stack<string> _paths = new Stack<string>();

        private Transform _root;
        private float _time = 0f;
        private int Count => _dataBehaviours.Count;
        DataComponentNormal _dataComponentNormal;
        private DrawBehaviour _drawBehaviour = new DrawBehaviour();
        private List<List<DataBehaviour>> _dataBehaviours = new List<List<DataBehaviour>>();
        private EditorDelegate.OnDataComponentChanged _onDataComponentChange;
        private EditorDelegate.OnComponentInfoHeightChange _onComponentInfoHeightChange;
        public void Init(DataComponent dataComponent, Transform root,
            EditorDelegate.OnComponentInfoHeightChange onComponentInfoHeightChange,
            EditorDelegate.OnDataComponentChanged onDataComponentChanged)
        {
            _dataComponentNormal = dataComponent as DataComponentNormal;
            _root = root;
            _onComponentInfoHeightChange = onComponentInfoHeightChange;
            _onDataComponentChange = onDataComponentChanged;

            CollectInfo();

            BindGameObject();
            _drawBehaviour.Init(DelDataBehaviour, OnDataBehaviourChanged);
        }

        private void CollectInfo()
        {
            ClearCache();
            foreach (DataBehaviour dataBehaviour in _dataComponentNormal.DataBehaviours)
                if (dataBehaviour != null)
                    InsertDataBehaviour(dataBehaviour);
        }

        private void InsertDataBehaviour(DataBehaviour dataBehaviour)
        {
            bool insert = false;
            for (int i = 0; i < _dataBehaviours.Count; i++)
            {
                insert = CanInsert(_dataBehaviours[i], dataBehaviour, out float t);
                _time = Mathf.Max(_time, t);
                if (insert)
                {
                    _dataBehaviours[i].Add(dataBehaviour);
                    break;
                }
            }
            if (!insert)
                _dataBehaviours.Add(new List<DataBehaviour>() { dataBehaviour });
        }

        private void RemoveDataBehaviour(DataBehaviour dataBehaviour)
        {
            if (_dataComponentNormal.DataBehaviours.Contains(dataBehaviour))
            {
                _dataComponentNormal.DataBehaviours.Remove(dataBehaviour);
                CollectInfo();
            }
        }

        public void BindGameObject()
        {
            if (Target == null)
            {
                if (_dataComponentNormal == null || string.IsNullOrEmpty(_dataComponentNormal.Path)) return;

                // _GameObject = mRoot.Find(mDataComponentNormal.Path).gameObject;
                var path = _dataComponentNormal.Path;
                var obj = Const.COMPONENT_TARGET_ROOT.Equals(path) ? _root : (_root != null ? _root.Find(path) : null);
                if (null != obj) Target = obj.gameObject;
            }
        }

        public bool UpdateGameObject(GameObject n)
        {
            bool valid = CheckPath(_root, n);
            if (valid) Target = n;
            return valid;
        }

        private bool CheckPath(Transform root, GameObject go)
        {
            if (go == null)
            {
                _dataComponentNormal.Path = string.Empty;
                return true;
            }
            Transform t = go.transform;
            _paths.Clear();
            while (t != null)
            {
                if (t == root)
                    break;
                _paths.Push(t.name);
                t = t.parent;
            }
            if (t == null)
                return false;
            _dataComponentNormal.Path = _paths.Count > 0 ? System.IO.Path.Combine(_paths.ToArray()).Replace("\\", "/") : Const.COMPONENT_TARGET_ROOT;
            _paths.Clear();
            return true;
        }

        private bool CanInsert(List<DataBehaviour> list, DataBehaviour element, out float eTime)
        {
            bool insert = true;
            DataBehaviour eNormal = element;
            float eDelay = eNormal.EnterTime;
            float eEnd = Mathf.Max(eNormal.ExitTime, eNormal.EnterTime + _behaviourTimeMin);
            eTime = eEnd;
            for (int i = 0; i < list.Count; i++)
            {
                DataBehaviour normal = list[i];
                if (normal == element) continue;

                float normalDelay = normal.EnterTime;
                float normalEnd = Mathf.Max(normal.ExitTime, normal.EnterTime + _behaviourTimeMin);
                if ((normalDelay <= eDelay && normalEnd > eDelay) ||
                    (normalDelay < eEnd && normalEnd >= eEnd) ||
                    normalDelay <= eDelay && normalEnd > eEnd ||
                    normalDelay >= eDelay && normalEnd < eEnd)
                {
                    insert = false;
                    break;
                }
            }
            return insert;
        }

        public void DrawBehaviour(in Rect rect, DrawBehaviourParams drawBehaviourParams)
        {
            _drawBehaviour.DrawBehavioursArea(in rect, drawBehaviourParams);
        }

        private void CallHeightChange(float offset)
        {
            if (offset != 0)
            {
                _onComponentInfoHeightChange?.Invoke(offset);
            }
        }

        private void CallComponentInfoChange()
        {
            _onDataComponentChange?.Invoke();
        }

        public void AddDataBehaviour(DataBehaviour behaviournormal)
        {
            if (_dataComponentNormal == null)
            {
                return;
            }
            float o = Height;
            _dataComponentNormal.DataBehaviours.Add(behaviournormal);
            InsertDataBehaviour(behaviournormal);
            CallHeightChange(Height - o);
            CallComponentInfoChange();
        }

        public void DelDataBehaviour(DataBehaviour behaviournormal)
        {
            float o = Height;
            RemoveDataBehaviour(behaviournormal);
            CallHeightChange(Height - o);
            CallComponentInfoChange();
        }

        private void OnDataBehaviourChanged(DataBehaviour normal)
        {
            List<DataBehaviour> tlist = null;
            foreach (var list in _dataBehaviours)
            {
                if (list.Contains(normal))
                {
                    if (!CanInsert(list, normal, out float _))
                    {
                        tlist = list;
                    }
                    break;
                }
            }
            if (tlist != null)
            {
                float o = Height;
                if (tlist.Contains(normal))
                {
                    tlist.Remove(normal);
                    InsertDataBehaviour(normal);
                }
                CallHeightChange(Height - o);
            }
            CallComponentInfoChange();
        }

        public void Recycle()
        {
            _onComponentInfoHeightChange = null;
            _onDataComponentChange = null;
            _drawBehaviour.Clear();
            ClearCache();

            _dataComponentNormal = null;
            _root = null;
            Target = null;
        }

        private void ClearCache()
        {
            foreach (List<DataBehaviour> dbs in _dataBehaviours)
            {
                dbs.Clear();
            }
            _dataBehaviours.Clear();
        }
    }
}