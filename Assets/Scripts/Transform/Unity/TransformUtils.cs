using UnityEngine;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Утилиты для конвертации позиций и вращения между Unity и ECS.
    /// </summary>
    public static class TransformUtils
    {
        private const float DEFAULT_DEPTH = 0f;

        public static Vector3 PositionToVector3(in Asteroids.Utils.Vector2 position)
        {
            return new Vector3(position.X, position.Y, DEFAULT_DEPTH);
        }

        public static Quaternion RotationToQuaternion(in float radians)
        {
            return Quaternion.AngleAxis(radians * Mathf.Rad2Deg, Vector3.forward);
        }

        public static Asteroids.Utils.Vector2 Vector3ToPosition(in Vector3 position)
        {
            return new Asteroids.Utils.Vector2(position.x, position.y);
        }

        public static float QuaternionToRotation(in Quaternion quaternion)
        {
            return quaternion.eulerAngles.z;
        }
    }
}