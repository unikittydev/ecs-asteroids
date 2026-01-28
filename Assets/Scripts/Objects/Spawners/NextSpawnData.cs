using Leopotam.EcsProto;

namespace Asteroids.Objects.Spawners
{
    /// <summary>
    /// Данные о следующем спавне объекта.
    /// </summary>
    public struct NextSpawnData
    {
        /// <summary>
        /// Префаб.
        /// </summary>
        public ProtoEntity Prefab;
        /// <summary>
        /// Сколько инстансов префаба заспавнить.
        /// </summary>
        public int SpawnCount;
        /// <summary>
        /// Через сколько времени произойдёт спавн.
        /// </summary>
        public float SpawnTimeDuration;
        /// <summary>
        /// Расстояние спавна от центра уровня.
        /// </summary>
        public float SpawnDistance;
        /// <summary>
        /// Вращать объект при спавне?
        /// </summary>
        public bool RandomizeRotation;
        /// <summary>
        /// Счётчик спавна.
        /// </summary>
        public float Counter;
    }
}