using Leopotam.EcsProto;

namespace Asteroids.Transform
{
    /// <summary>
    /// Аспект Transform'ов.
    /// </summary>
    public class TransformAspect : AspectBase
    {
        [CreatePool] public ProtoPool<Position> Position;
        [CreatePool] public ProtoPool<Rotation> Rotation;
        [CreatePool] public ProtoPool<Parent> Parent;
    }
}