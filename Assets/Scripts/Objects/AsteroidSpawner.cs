using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public struct AsteroidSpawner
    {
         public ProtoEntity Prefab;
         public int MinSpawnCount;
         public int MaxSpawnCount;
         public float MinSpawnTimeDuration;
         public float MaxSpawnTimeDuration;
         public float MinSpawnDistance;
         public float MaxSpawnDistance;
         public float MinSpawnVelocity;
         public float MaxSpawnVelocity;
         public float MinSpawnTorque;
         public float MaxSpawnTorque;
    }
}