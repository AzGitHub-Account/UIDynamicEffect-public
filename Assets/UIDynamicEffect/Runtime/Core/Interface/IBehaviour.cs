using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public interface IBehaviour
    {
        /// <summary>尝试构建行为节点</summary>
        bool TryBuild(ParseContext context, DataBehaviour dataBehaviour, Transform transform);
        /// <summary释放行为节点</summary>
        void Release();

        void Parse(Transform transform, DataBehaviour dataBehaviour);
        void SetRootId(int ID);
    }
}