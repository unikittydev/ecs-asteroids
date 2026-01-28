using Leopotam.EcsProto;

namespace Asteroids.Player
{
    public class PlayerAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PlayerInput> PlayersInput;
        [CreatePool] public ProtoPool<PlayerMovementSpeed> PlayersSpeed;
        [CreatePool] public ProtoPool<PlayerWeapons> PlayerWeapons;
        [CreatePool] public ProtoPool<PlayerTag> Players;
        [CreatePool] public ProtoPool<IsFiringMainTag> IsFiringMain;
        [CreatePool] public ProtoPool<IsFiringAbilityTag> IsFiringAbility;
        [CreatePool] public ProtoPool<PlayerScore> PlayerScore;
    }
}