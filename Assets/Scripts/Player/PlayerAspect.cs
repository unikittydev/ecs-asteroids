using Leopotam.EcsProto;

namespace Asteroids.Player
{
    /// <summary>
    /// Аспект игрока.
    /// </summary>
    public class PlayerAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PlayerInput> PlayersInput;
        [CreatePool] public ProtoPool<PlayerMovementSpeed> PlayersSpeed;
        [CreatePool] public ProtoPool<PlayerWeapons> PlayerWeapons;
        [CreatePool] public ProtoPool<PlayerTag> Players;
        [CreatePool] public ProtoPool<IsFiringBulletsTag> IsFiringMain;
        [CreatePool] public ProtoPool<IsFiringLaserTag> IsFiringAbility;
        [CreatePool] public ProtoPool<PlayerScore> PlayerScore;
        [CreatePool] public ProtoPool<PlayerDamageOnCollision> PlayerDamageOnCollision;
    }
}