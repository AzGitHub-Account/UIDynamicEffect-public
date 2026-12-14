using UnityEngine;

namespace UIDynamicEffect.Editor
{
    public static class TimeTools
    {
        public static float P2T(float distance, float totalPixel, float totalTime)
        {
            if (totalPixel <= 0)
                return 1f;
            return Mathf.Max(distance, 0f) * (totalTime / totalPixel);
        }

        public static float T2P(float time, float beginPos, float totalPixel, float totalTime)
        {
            if (totalTime <= 0)
                return 0f;
            return Mathf.Max(time, 0f) * (totalPixel / totalTime) + beginPos;
        }
    }
}