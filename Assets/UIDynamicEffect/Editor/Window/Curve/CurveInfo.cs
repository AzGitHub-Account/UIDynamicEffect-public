using UnityEngine;
using UIDynamicEffect.Runtime;

namespace UIDynamicEffect.Editor
{
    public class CurveInfo
    {
        public string Name;
        public string EditName;
        public DataCurve _dataCurve;

        public CurveInfo(string name)
        {
            Name = name;
            EditName = name;
        }

        public CurveInfo(string name, DataCurve dataCurve) : this(name)
        {
            _dataCurve = dataCurve;
        }

        public CurveInfo(string name, AnimationCurve curve) : this(name)
        {
            if (curve == null) return;
            _dataCurve = new DataCurve() { Curve = curve };
        }

        public bool IsSame(string name) { return string.Equals(Name, name); }

        public AnimationCurve Get => _dataCurve?.Get();

        public void UseEditName()
        {
            if (!string.Equals(Name, EditName))
            {
                EditName = ConfigCache.GetName(EditName);
                Name = EditName;
            }
        }

        public void Load()
        {
            _dataCurve = ConfigCache.Instance.LoadSync<DataCurve>(Name, CacheType.Curve);
        }
    }
}