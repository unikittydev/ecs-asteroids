using Leopotam.EcsProto;

namespace Asteroids.Objects.Asteroids
{
    /// <summary>
    /// Аспект астероидов.
    /// </summary>
    public class AsteroidAspect : AspectBase
    {
        [CreatePool] public ProtoPool<AsteroidTag> AsteroidTags;
        [CreatePool] public ProtoPool<AsteroidSpawnData> AsteroidSpawnData;
    }
}