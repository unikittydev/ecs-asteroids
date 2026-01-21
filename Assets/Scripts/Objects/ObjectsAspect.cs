using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class ObjectsAspect : AspectBase
    {
        [CreatePool] public ProtoPool<ObstacleTag> ObstacleTag;
    }
}