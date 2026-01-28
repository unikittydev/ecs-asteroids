using Asteroids.Utils;

namespace Asteroids.Aliens
{
    /// <summary>
    /// Данные о движении летающей тарелки.
    /// </summary>
    public struct AlienMovement
    {
        /// <summary>
        /// Макс. скорость тарелки.
        /// </summary>
        public float MaxVelocity;
        /// <summary>
        /// Плавность изменения скорости при смене направления движения.
        /// </summary>
        public float EaseSpeed;
        /// <summary>
        /// Текущая желаемая скорость.
        /// </summary>
        public Vector2 DesiredVelocity;
    }
}