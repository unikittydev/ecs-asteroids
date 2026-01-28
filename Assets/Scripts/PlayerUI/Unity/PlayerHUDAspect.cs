using Leopotam.EcsProto;

namespace Asteroids.PlayerUI.Unity
{
    /// <summary>
    /// Аспект Heads-Up Display игрока.
    /// </summary>
    public class PlayerHUDAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PlayerHealthViewTag> PlayerHealthViewTag;
        [CreatePool] public ProtoPool<PlayerLaserViewTag> PlayerLaserViewTag;
        [CreatePool] public ProtoPool<PlayerPositionViewTag> PlayerPositionViewTag;
        [CreatePool] public ProtoPool<PlayerSpeedViewTag> PlayerSpeedViewTag;
        [CreatePool] public ProtoPool<PlayerLoseScreenViewTag> PlayerLoseScreenViewTag;
    }
}