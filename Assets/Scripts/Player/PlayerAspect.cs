using Leopotam.EcsProto;

namespace Asteroids.Player
{
    /// <summary>
    /// Аспект игрока.
    /// </summary>
    public class PlayerAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PlayerInput> PlayerInput;
        [CreatePool] public ProtoPool<PlayerMovementSpeed> PlayerMovementSpeed;
        [CreatePool] public ProtoPool<PlayerWeapons> PlayerWeapons;
        [CreatePool] public ProtoPool<PlayerTag> PlayerTag;
        [CreatePool] public ProtoPool<IsFiringBulletsTag> IsFiringBulletsTag;
        [CreatePool] public ProtoPool<IsFiringLaserTag> IsFiringLaserTag;
        [CreatePool] public ProtoPool<PlayerScore> PlayerScore;
        [CreatePool] public ProtoPool<PlayerDamageOnCollision> PlayerDamageOnCollision;
    }
}