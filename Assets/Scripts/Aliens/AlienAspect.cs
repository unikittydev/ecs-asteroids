using Leopotam.EcsProto;

namespace Asteroids.Aliens
{
    public class AlienAspect : AspectBase
    {
        [CreatePool] public ProtoPool<AlienTag> AlienTags;
        [CreatePool] public ProtoPool<AlienBrain> AlienBrains;
        [CreatePool] public ProtoPool<AlienMovement> AlienMovements;
    }
}