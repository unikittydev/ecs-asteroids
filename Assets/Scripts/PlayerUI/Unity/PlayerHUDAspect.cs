using Leopotam.EcsProto;

namespace Asteroids.PlayerUI.Unity
{
    /// <summary>
    /// Аспект Heads-Up Display игрока.
    /// </summary>
    public class PlayerHUDAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PlayerHealthViewTag> HealthViewTag;
        [CreatePool] public ProtoPool<PlayerLaserViewTag> LaserViewTag;
        [CreatePool] public ProtoPool<PlayerPositionViewTag> PositionViewTag;
        [CreatePool] public ProtoPool<PlayerSpeedViewTag> SpeedViewTag;
        [CreatePool] public ProtoPool<PlayerLoseScreenViewTag> LoseScreenViewTag;
    }
}