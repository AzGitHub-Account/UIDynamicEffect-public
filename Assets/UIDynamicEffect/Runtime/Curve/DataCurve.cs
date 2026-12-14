using MessagePack;
using UnityEngine;

namespace UIDynamicEffect.Runtime
{
    [MessagePackObject]
    [UnionTag(typeof(DataCurve), 1)]
    public abstract class DataCurveBase
    {
        [Key(0)] public AnimationCurve Curve;
    }

    [MessagePackObject]
    public class DataCurve : DataCurveBase
    {
        public AnimationCurve Get()
        {
            return Curve;
        }

        public void Recycle()
        {
            Curve = null;
        }
    }
}