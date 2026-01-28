using Asteroids.Objects.HealthSystem;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    /// <summary>
    /// Система набора очков.
    /// </summary>
    public class PlayerScoreSystem : SystemBase
    {
        [GetAspect] private HealthAspect _healthAspect;
        [GetAspect] private PlayerAspect _playerAspect;

        private IProtoIt _damageIt = ProtoIterator
            .Include<DealDamageRequest>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity damageRequestE in _damageIt)
            {
                (ProtoEntity source, ProtoEntity target, int _, float? _) = _healthAspect.GetDealDamageRequestData(damageRequestE);

                bool playerIsDead = _healthAspect.IsDeadTag.Has(source);
                bool targetIsSource = source == target;
                bool targetIsDead = _healthAspect.IsDeadTag.Has(target);
                bool targetIsInvincible = _healthAspect.Invincible.Has(target);

                if (_playerAspect.PlayerScore.Has(source) && !playerIsDead && !targetIsSource && !targetIsDead && !targetIsInvincible)
                {
                    ref PlayerScore score = ref _playerAspect.PlayerScore.Get(source);
                    score.Value++;
                }
            }
        }
    }
}