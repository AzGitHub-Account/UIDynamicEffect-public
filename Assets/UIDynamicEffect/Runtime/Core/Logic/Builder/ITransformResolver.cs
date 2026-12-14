using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public interface ITransformResolver
    {
        Transform Resolve(int rootId, string path);
    }
}