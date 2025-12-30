using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class AsteroidAspect : AspectBase
    {
        [CreatePool] public ProtoPool<AsteroidTag> AsteroidTags;
    }
}