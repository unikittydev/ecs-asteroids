using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    /// <summary>
    /// Аспект для препятствий
    /// </summary>
    public class ObstacleAspect : AspectBase
    {
        [CreatePool] public ProtoPool<ObstacleTag> ObstacleTag;
    }
}