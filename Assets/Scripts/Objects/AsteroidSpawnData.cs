using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public struct AsteroidSpawnData
    {
        public ProtoEntity ChildAsteroid;
        public int SpawnCount;
        public float SpawnDistance;
        public float SpawnSpeed;
    }
}