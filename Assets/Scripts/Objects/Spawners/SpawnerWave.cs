using Leopotam.EcsProto;

namespace Asteroids.Objects.Spawners
{
    /// <summary>
    /// Параметры рандома при спавне.
    /// </summary>
    public struct SpawnerWave
    {
        /// <summary>
        /// Префаб.
        /// </summary>
        public ProtoEntity Prefab;
        /// <summary>
        /// Мин. кол-во объектов.
        /// </summary>
        public int MinSpawnCount;
        /// <summary>
        /// Макс. кол-во объектов.
        /// </summary>
        public int MaxSpawnCount;
        /// <summary>
        /// Мин. время до спавна.
        /// </summary>
        public float MinSpawnTimeDuration;
        /// <summary>
        /// Макс. время до спавна.
        /// </summary>
        public float MaxSpawnTimeDuration;
        /// <summary>
        /// Мин. кол-во объектов.
        /// </summary>
        public float MinSpawnDistance;
        /// <summary>
        /// Макс. дистанция от центра уровня до спавна.
        /// </summary>
        public float MaxSpawnDistance;
        /// <summary>
        /// Вращать объект при спавне?
        /// </summary>
        public bool RandomizeRotation;
    }
}