using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public struct NextSpawnData
    {
        public ProtoEntity Prefab;
        public int SpawnCount;
        public float SpawnTimeDuration;
        public float SpawnDistance;

        public float Counter;
    }
}