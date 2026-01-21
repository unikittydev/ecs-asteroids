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
        public static Vector2 Normalize(in Vector2 vector)
        {
            return vector / Magnitude(vector);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 NormalizeSafe(in Vector2 vector)
        {
            float sqrMagnitude = SqrMagnitude(vector);
            return sqrMagnitude == 0f ? Vector2.Zero : vector / MathF.Sqrt(sqrMagnitude);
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
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);

            return new Vector2(
                vector.X * cos - vector.Y * sin,
                vector.X * sin + vector.Y * cos
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void LocalToWorld(
            in Vector2 parentPosition, in float parentRotation,
            in Vector2 localPosition, in float localRotation,
            out Vector2 position, out float rotation)
        {
            position = parentPosition + Rotate(localPosition, parentRotation);
            rotation = parentRotation + localRotation;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WorldToLocal(
            in Vector2 parentPosition, in float parentRotation,
            in Vector2 position, in float rotation,
            out Vector2 localPosition, out float localRotation)
        {
            Vector2 delta = position - parentPosition;
            localPosition = Rotate(delta, -parentRotation);
            localRotation = rotation - parentRotation;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 LocalToWorldPosition(
            in Vector2 parentPosition, in float parentRotation,
            in Vector2 localPosition)
        {
            return parentPosition + Rotate(localPosition, parentRotation);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 WorldToLocalPosition(
            in Vector2 parentPosition, in float parentRotation,
            in Vector2 worldPosition)
        {
            Vector2 delta = worldPosition - parentPosition;
            return Rotate(delta, -parentRotation);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float LocalToWorldRotation(
            in float parentRotation, in float localRotation)
        {
            return parentRotation + localRotation;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float WorldToLocalRotation(
            in float parentRotation, in float worldRotation)
        {
            return worldRotation - parentRotation;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Angle(in Vector2 from, in Vector2 to)
        {
            float dot = Dot(Normalize(from), Normalize(to));
            dot = MathF.Max(-1f, MathF.Min(1f, dot));
            return MathF.Acos(dot);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 RotateTowards(in Vector2 from, in Vector2 to, float t)
        {
            if (t <= 0f) return from;
            if (t >= 1f) return to;

            float angleFrom = MathF.Atan2(from.Y, from.X);
            float angleTo = MathF.Atan2(to.Y, to.X);
            float deltaAngle = DeltaAngleRad(angleFrom, angleTo);

            float angle = angleFrom + deltaAngle * t;
            float length = MathUtils.Lerp(Magnitude(from), Magnitude(to), t);

            return new Vector2(MathF.Cos(angle) * length, MathF.Sin(angle) * length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static float DeltaAngleRad(float current, float target)
        {
            float delta = ((target - current + MathF.PI) % (2 * MathF.PI)) - MathF.PI;
            return delta < -MathF.PI ? delta + 2 * MathF.PI : delta;
        }
    }
}