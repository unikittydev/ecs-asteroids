using Leopotam.EcsProto;

namespace Asteroids.Aliens
{
    /// <summary>
    /// Аспект для летающих тарелок.
    /// </summary>
    public class AlienAspect : AspectBase
    {
        [CreatePool] public ProtoPool<AlienTag> AlienTag;
        [CreatePool] public ProtoPool<AlienBrain> AlienBrain;
        [CreatePool] public ProtoPool<AlienMovement> AlienMovement;
    }
}