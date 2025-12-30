using System;
using System.Runtime.CompilerServices;

namespace Asteroids.Utils
{
    public static class VectorUtils
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Distance(Vector2 left, Vector2 right)
        {
            float dx = right.X - left.X;
            float dy = right.Y - left.Y;
            return Magnitude(dx, dy);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float SqrDistance(Vector2 left, Vector2 right)
        {
            float dx = right.X - left.X;
            float dy = right.Y - left.Y;
            return SqrMagnitude(dx, dy);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Magnitude(float x, float y)
        {
            return MathF.Sqrt(SqrMagnitude(x, y));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Magnitude(Vector2 vector)
        {
            return MathF.Sqrt(SqrMagnitude(vector));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float SqrMagnitude(float x, float y)
        {
            return x * x + y * y;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float SqrMagnitude(Vector2 vector)
        {
            return SqrMagnitude(vector.X, vector.Y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Clamp(Vector2 vector, float maxLength)
        {
            float sqrMagnitude = SqrMagnitude(vector);
            if (sqrMagnitude <= maxLength * maxLength)
                return vector;

            float magnitude = MathF.Sqrt(sqrMagnitude);
            float xClamped = vector.X / magnitude;
            float yClamped = vector.Y / magnitude;
            return new Vector2(xClamped * maxLength, yClamped * maxLength);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 VectorFromAngle(float angle)
        {
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);

            return new Vector2(cos, sin);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 ForwardVector(float angle)
        {
            return VectorFromAngle(angle);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Dot(Vector2 left, Vector2 right)
        {
            return left.X * right.X + left.Y * right.Y;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Cross(Vector2 left, Vector2 right)
        {
            return left.X * right.Y - left.Y * right.X;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Rotate(Vector2 vector, float angle)
        {
            Vector2 u = ForwardVector(angle);
            Vector2 uPerp = new(-u.Y, u.X);

            float dot = Dot(vector, u);
            float cross = Cross(vector, u);

            return dot * u + cross * uPerp;
        }
    }
}