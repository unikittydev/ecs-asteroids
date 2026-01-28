using Leopotam.EcsProto;

namespace Asteroids.Player.Unity
{
    /// <summary>
    /// Аспект Heads-Up Display игрока.
    /// </summary>
    public class PlayerHUDAspect : AspectBase
    {
        [CreatePool] public ProtoPool<HealthViewTag> HealthViewTag;
        [CreatePool] public ProtoPool<LaserViewTag> LaserViewTag;
        [CreatePool] public ProtoPool<PositionViewTag> PositionViewTag;
        [CreatePool] public ProtoPool<SpeedViewTag> SpeedViewTag;
        [CreatePool] public ProtoPool<LoseScreenViewTag> LoseScreenViewTag;
    }
}