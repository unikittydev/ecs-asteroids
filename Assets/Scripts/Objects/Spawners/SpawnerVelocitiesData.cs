namespace Asteroids.Objects.Spawners
{
    /// <summary>
    /// Параметры рандома скоростей при спавне.
    /// </summary>
    public struct SpawnerVelocitiesData
    {
        /// <summary>
        /// Мин. скорость объекта.
        /// </summary>
        public float MinSpawnVelocity;
        /// <summary>
        /// Макс. скорость объекта.
        /// </summary>
        public float MaxSpawnVelocity;
        /// <summary>
        /// Мин. вращение объекта.
        /// </summary>
        public float MinSpawnTorque;
        /// <summary>
        /// Макс. вращение объекта.
        /// </summary>
        public float MaxSpawnTorque;
    }
}