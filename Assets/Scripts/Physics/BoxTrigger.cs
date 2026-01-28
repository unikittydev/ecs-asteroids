using Asteroids.Utils;

namespace Asteroids.Physics
{
    /// <summary>
    /// Прямоугольный триггер.
    /// </summary>
    public struct BoxTrigger
    {
        /// <summary>
        /// Смещение центра триггера от объекта.
        /// </summary>
        public Vector2 Offset;
        /// <summary>
        /// Половина размера триггера.
        /// </summary>
        public Vector2 Extends;
    }
}