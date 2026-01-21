using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public struct SpawnerWave
    {
         public ProtoEntity Prefab;
         public int MinSpawnCount;
         public int MaxSpawnCount;
         public float MinSpawnTimeDuration;
         public float MaxSpawnTimeDuration;
         public float MinSpawnDistance;
         public float MaxSpawnDistance;
    }
}