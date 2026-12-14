using UnityEngine;
using UIDynamicEffect.Runtime;


namespace UIDynamicEffect.Editor
{
    public class PrefabInfo : IScrollViewItemInfo, IPoolElement
    {
        public string GUID;
        public string Name;
        public string Path;
        public GameObject Asset;
        public GameObject GO;

        public override string Title
        {
            get { return Name; }
        }

        public void Load(Transform root)
        {
            if (!string.IsNullOrEmpty(Path))
            {
                GO = GameObject.Instantiate(Asset);
                GO.transform.SetParent(root, false);
            }
        }

        public void Ping()
        {
            if (GO != null)
            {
                UnityEditor.Selection.activeGameObject = GO;
            }
        }

        public void Recycle()
        {
            GUID = string.Empty;
            Name = string.Empty;
            Path = string.Empty;
            Asset = null;
            if (GO != null)
            {
                GameObject.DestroyImmediate(GO);
                GO = null;
            }
        }
    }

}