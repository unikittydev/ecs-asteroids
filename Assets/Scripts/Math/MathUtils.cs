using System;
using System.Runtime.CompilerServices;

namespace Asteroids.Utils
{
    /// <summary>
    /// Утилиты для расчётов, которых нет в <see cref="MathF"/>.
    /// </summary>
    public static class MathUtils
    {
        public const float PI = 3.1415927f;
        public const float TAU = 3.1415927f * 2f;

        public const float E = 2.7182818f;
        public const float SQRT2 = 1.4142135f;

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

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Lerp(float a, float b, float t)
        {
            return t * b + (1f - t) * a;
        }
    }
}