using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Prefabs
{
    /// <summary>
    /// Запрос на установление данных о Transform при создании префаба.
    /// </summary>
    public struct SetTransformRequest
    {
        /// <summary>
        /// Родитель. Может отсутствовать.
        /// </summary>
        public ProtoEntity? Parent;
        /// <summary>
        /// Позиция.
        /// </summary>
        public Vector2 Position;
        /// <summary>
        /// Вращение.
        /// </summary>
        public float Radians;
    }
}