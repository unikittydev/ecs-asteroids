using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class AsteroidAspect : AspectBase
    {
        [CreatePool] public ProtoPool<AsteroidTag> AsteroidTags;
        [CreatePool] public ProtoPool<AsteroidSpawner> AsteroidSpawners;
        [CreatePool] public ProtoPool<AsteroidNextSpawnData> AsteroidSpawnersNext;
        [CreatePool] public ProtoPool<AsteroidSpawnData> AsteroidSpawnData;
    }
}