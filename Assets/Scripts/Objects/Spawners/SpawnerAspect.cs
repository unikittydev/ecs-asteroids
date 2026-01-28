using Leopotam.EcsProto;

namespace Asteroids.Objects.Spawners
{
    /// <summary>
    /// Аспект спавнеров.
    /// </summary>
    public class SpawnerAspect : AspectBase
    {
        [CreatePool] public ProtoPool<SpawnerWave> SpawnerWave;
        [CreatePool] public ProtoPool<NextSpawnData> NextSpawnData;
        [CreatePool] public ProtoPool<SpawnerVelocitiesData> SpawnerVelocitiesData;
        [CreatePool] public ProtoPool<NextSpawnVelocitiesData> NextSpawnVelocitiesData;
    }
}