using System;
using System.Runtime.CompilerServices;

namespace Asteroids.Utils
{
    public static class MathUtils
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Clamp(float value, float min, float max)
        {
            return MathF.Min(Math.Max(value, min), max);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Clamp01(float value)
        {
            return MathF.Min(Math.Max(value, 0f), 1f);
        }
    }
}