using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public static class LerpUtils
    {
        public static float LerpFloat(float from, float to, float rate)
        {
            return rate * (to - from) + from;
        }

        public static Vector3 LerpVector3(Vector3 from, Vector3 to, float rate)
        {
            return Vector3.LerpUnclamped(from, to, rate);
        }

        public static Color LerpColor(Color from, Color to, float rate)
        {
            return Color.LerpUnclamped(from, to, rate);
        }

        public static int LerpCeil2Int(int from, int to, float rate)
        {
            return Mathf.CeilToInt(rate * (to - from) + from);
        }
    }
}