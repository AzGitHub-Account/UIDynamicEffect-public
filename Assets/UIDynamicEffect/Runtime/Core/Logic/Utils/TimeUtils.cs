using System;
using UnityEngine;


namespace UIDynamicEffect.Runtime
{
    public static class TimeUtils
    {
        public static long GetNowTimeStamp() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        public static float GetLoopTime(float cur, float max, LoopMode loopMode)
        {
            if (max <= 0) return 0f;
            switch (loopMode)
            {
                case LoopMode.Loop:
                    return cur % max;
                case LoopMode.Pingpong:
                    int direction = Mathf.FloorToInt(cur / max);
                    return direction % 2 == 0 ? cur % max : max - cur % max;
                case LoopMode.None:
                case LoopMode.Passive:
                default:
                    return cur;
            }
        }

        public static bool IsForward(float time, float duration)
        {
            if (duration <= 0) { return true; }
            float cycle = 2f * duration;
            float phase = time % cycle;
            return phase < duration;
        }
    }
}