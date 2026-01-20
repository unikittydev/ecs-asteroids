using Leopotam.EcsProto;

namespace Asteroids.Transform
{

    public class TransformAspect : AspectBase
    {
        [CreatePool] public ProtoPool<Position> Positions;
        [CreatePool] public ProtoPool<Rotation> Rotations;
        [CreatePool] public ProtoPool<Parent> Parents;
    }
}