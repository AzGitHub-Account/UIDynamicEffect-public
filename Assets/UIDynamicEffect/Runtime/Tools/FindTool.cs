using UnityEngine;
using System.Collections.Generic;


namespace UIDynamicEffect.Runtime
{
    public static class FindTool
    {
        private static Dictionary<int, FindInfo> _findInfos = new Dictionary<int, FindInfo>();

        public static void Mark(Transform root, int id)
        {
            if (id == Const.INVALID_RUNTIME_ID)
                return;
            FindInfo findInfo = GetFindInfo(id);
            if (findInfo == null)
            {
                findInfo = Pool.Instance.Get<FindInfo>();
                findInfo.SetRoot(root);
                _findInfos.Add(id, findInfo);
            }
        }

        public static void ClearMark(int ID)
        {
            if (_findInfos.TryGetValue(ID, out FindInfo findInfo))
            {
                _findInfos.Remove(ID);
                Pool.Instance.Recycle(findInfo);
            }
        }

        public static Transform Find(int ID, string path)
        {
            FindInfo findInfo = GetFindInfo(ID);
            if (findInfo != null)
                return findInfo.Find(path);
            return null;
        }

        public static void Recycle(int ID)
        {
            FindInfo info = GetFindInfo(ID);
            if (info != null)
            {
                _findInfos.Remove(ID);
                Pool.Instance.Recycle(info);
            }
        }

        public static void Clear()
        {
            foreach (var info in _findInfos)
            {
                Pool.Instance.Recycle(info.Value);
            }
            _findInfos.Clear();
        }

        public static int GetRuntimeId(GameObject gameObject)
        {
            if (gameObject == null)
                return Const.INVALID_RUNTIME_ID;
            return GetRuntimeId(gameObject.transform);
        }

        public static int GetRuntimeId(Transform transform)
        {
            if (transform == null)
                return Const.INVALID_RUNTIME_ID;
            return transform.GetInstanceID();
        }

        public static void LogFindInfo()
        {
            if (DefineConfig.DEBUG)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.AppendLine("Find cache:");
                foreach (var info in _findInfos)
                {
                    sb.Append("\tID=");
                    sb.AppendLine(info.Key.ToString());
                }
                Log.Normal(sb.ToString());
                sb.Clear();
            }
        }

        private static FindInfo GetFindInfo(int ID)
        {
            if (_findInfos.TryGetValue(ID, out FindInfo findInfo))
                return findInfo;
            return null;
        }
    }

    public class FindInfo : IPoolElement
    {
        private Transform _target;
        private Dictionary<string, Transform> _transforms = new Dictionary<string, Transform>();

        public void SetRoot(Transform root)
        {
            _target = root;
        }

        public Transform Find(string path)
        {
            Transform child;
            if (_transforms.TryGetValue(path, out child))
                return child;
            child = Const.COMPONENT_TARGET_ROOT.Equals(path) ? _target : _target.Find(path);
            _transforms.Add(path, child);
            return child;
        }

        public void Recycle()
        {
            _target = null;
            _transforms.Clear();
        }
    }
}