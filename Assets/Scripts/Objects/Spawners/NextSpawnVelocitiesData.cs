namespace Asteroids.Objects.Spawners
{
    /// <summary>
    /// Данные о выставлении скоростей при следующем спавне.
    /// </summary>
    public struct NextSpawnVelocitiesData
    {
        /// <summary>
        /// Длина скорости объекта.
        /// </summary>
        public float SpawnVelocity;
        /// <summary>
        /// Вращение объекта.
        /// </summary>
        public float SpawnTorque;
    }
}