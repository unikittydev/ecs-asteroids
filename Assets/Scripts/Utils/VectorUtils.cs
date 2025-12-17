using System;
using System.Runtime.CompilerServices;

namespace Asteroids.Utils
{
    public static class VectorUtils
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Distance(float x1, float x2, float y1, float y2)
        {
            float dx = x2 - x1;
            float dy = y2 - y1;
            return Magnitude(dx, dy);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float SqrDistance(float x1, float x2, float y1, float y2)
        {
            float dx = x2 - x1;
            float dy = y2 - y1;
            return SqrMagnitude(dx, dy);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Magnitude(float x, float y)
        {
            return MathF.Sqrt(SqrMagnitude(x, y));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float SqrMagnitude(float x, float y)
        {
            return x * x + y * y;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (float x, float y) Clamp(float x, float y, float maxLength)
        {
            float sqrMagnitude = SqrMagnitude(x, y);
            if (sqrMagnitude <= maxLength * maxLength)
                return (x, y);

            float magnitude = MathF.Sqrt(sqrMagnitude);
            float xClamped = x / magnitude;
            float yClamped = y / magnitude;
            return (xClamped * maxLength, yClamped * maxLength);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (float x, float y) VectorFromAngle(float angle)
        {
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);

            return (cos, sin);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (float x, float y) ForwardVector(float angle)
        {
            return VectorFromAngle(angle);
        }
    }
}