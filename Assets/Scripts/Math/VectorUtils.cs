using System;
using System.Runtime.CompilerServices;

namespace Asteroids.Utils
{
    public static class VectorUtils
    {
        /// <summary>
        /// Расстояние между векторами.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Distance(Vector2 left, Vector2 right)
        {
            float dx = right.X - left.X;
            float dy = right.Y - left.Y;
            return Magnitude(dx, dy);
        }

        /// <summary>
        /// Квадрат расстояния между векторами.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float SqrDistance(Vector2 left, Vector2 right)
        {
            float dx = right.X - left.X;
            float dy = right.Y - left.Y;
            return SqrMagnitude(dx, dy);
        }

        /// <summary>
        /// Длина вектора из компонентов x и y.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Magnitude(float x, float y)
        {
            return MathF.Sqrt(SqrMagnitude(x, y));
        }

        /// <summary>
        /// Длина вектора.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Magnitude(Vector2 vector)
        {
            return MathF.Sqrt(SqrMagnitude(vector));
        }

        /// <summary>
        /// Квадрат длины вектора из компонентов x и y.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float SqrMagnitude(float x, float y)
        {
            return x * x + y * y;
        }

        /// <summary>
        /// Квадрат длины вектора.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float SqrMagnitude(Vector2 vector)
        {
            return SqrMagnitude(vector.X, vector.Y);
        }

        /// <summary>
        /// Ограничивает длину вектора макс. длиной maxLength.
        /// </summary>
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

        /// <summary>
        /// Возвращает повёрнутый на угол вектор относительно оси OX против часовой стрелки.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 VectorFromAngle(float angle)
        {
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);

            return new Vector2(cos, sin);
        }

        /// <summary>
        /// Возвращает направление "вперёд" при вращении равном angle.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 ForwardVector(float angle)
        {
            return VectorFromAngle(angle);
        }

        /// <summary>
        /// Нормализует вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 Normalize(in Vector2 vector)
        {
            return vector / Magnitude(vector);
        }

        /// <summary>
        /// Нормализует вектор. Передача нулевого вектора вернёт его же.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 NormalizeSafe(in Vector2 vector)
        {
            float sqrMagnitude = SqrMagnitude(vector);
            return sqrMagnitude == 0f ? Vector2.Zero : vector / MathF.Sqrt(sqrMagnitude);
        }

        /// <summary>
        /// Скалярное произведение векторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Dot(Vector2 left, Vector2 right)
        {
            return left.X * right.X + left.Y * right.Y;
        }

        /// <summary>
        /// Аналог векторного произведения векторов для 2D-пространства.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Cross(Vector2 left, Vector2 right)
        {
            return left.X * right.Y - left.Y * right.X;
        }

        /// <summary>
        /// Поворачивает вектор на угол angle.
        /// </summary>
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

        /// <summary>
        /// Преобразует локальные координаты и вращение относительно позиции и вращения родителя в мировые.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void LocalToWorld(
            in Vector2 parentPosition, in float parentRotation,
            in Vector2 localPosition, in float localRotation,
            out Vector2 position, out float rotation)
        {
            position = parentPosition + Rotate(localPosition, parentRotation);
            rotation = parentRotation + localRotation;
        }

        /// <summary>
        /// Преобразует мировые координаты и вращение в локальные относительно позиции и вращения родителя.
        /// </summary>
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

        /// <summary>
        /// Преобразует локальные координаты относительно позиции и вращения родителя в мировые.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 LocalToWorldPosition(
            in Vector2 parentPosition, in float parentRotation,
            in Vector2 localPosition)
        {
            return parentPosition + Rotate(localPosition, parentRotation);
        }

        /// <summary>
        /// Преобразует мировые координаты в локальные относительно позиции и вращения родителя.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 WorldToLocalPosition(
            in Vector2 parentPosition, in float parentRotation,
            in Vector2 worldPosition)
        {
            Vector2 delta = worldPosition - parentPosition;
            return Rotate(delta, -parentRotation);
        }

        /// <summary>
        /// Преобразует локальное вращение относительно вращения родителя в мировое.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float LocalToWorldRotation(
            in float parentRotation, in float localRotation)
        {
            return parentRotation + localRotation;
        }

        /// <summary>
        /// Преобразует мировое вращение в локальное относительно вращения родителя.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float WorldToLocalRotation(
            in float parentRotation, in float worldRotation)
        {
            return worldRotation - parentRotation;
        }

        /// <summary>
        /// Считает угол между двумя векторами.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Angle(in Vector2 from, in Vector2 to)
        {
            float dot = Dot(Normalize(from), Normalize(to));
            dot = MathF.Max(-1f, MathF.Min(1f, dot));
            return MathF.Acos(dot);
        }

        /// <summary>
        /// Разворачивает вектор from к вектору to по параметру t [0, 1]
        /// </summary>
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
            float delta = (target - current + MathUtils.PI) % MathUtils.TAU - MathUtils.PI;
            return delta < -MathUtils.PI ? delta + MathUtils.TAU : delta;
        }
    }
}