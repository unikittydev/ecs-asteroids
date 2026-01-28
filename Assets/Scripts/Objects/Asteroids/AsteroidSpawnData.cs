using Leopotam.EcsProto;

namespace Asteroids.Objects.Asteroids
{
    /// <summary>
    /// Данные о спавне более мелких астероидов.
    /// </summary>
    public struct AsteroidSpawnData
    {
        /// <summary>
        /// Дочерний астероид.
        /// </summary>
        public ProtoEntity ChildAsteroid;
        /// <summary>
        /// Кол-во создаваемых астероидов.
        /// </summary>
        public int SpawnCount;
        /// <summary>
        /// Расстояние от центра астероида для спавна.
        /// </summary>
        public float SpawnDistance;
        /// <summary>
        /// Скорость разлетания обломков.
        /// </summary>
        public float SpawnSpeed;
    }
}