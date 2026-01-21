using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public struct AsteroidNextSpawnData
    {
        public ProtoEntity Prefab;
        public int SpawnCount;
        public float SpawnTimeDuration;
        public float SpawnDistance;
        public float SpawnVelocity;
        public float SpawnTorque;

        public float Counter;
    }
}