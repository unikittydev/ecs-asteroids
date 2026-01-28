using System;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects.HealthSystem
{
    /// <summary>
    /// Система нанесения урона.
    /// </summary>
    public class DamageSystem : SystemBase
    {
        [GetAspect] private HealthAspect _healthAspect;

        private IProtoIt _it = ProtoIterator
            .Include<DealDamageRequest>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity eRequest in _it)
            {
                (ProtoEntity source, ProtoEntity target, int damage, float? invincibilityDuration) = _healthAspect.GetDealDamageRequestData(eRequest);

                if (_healthAspect.Health.Has(target) && !_healthAspect.IsDeadTag.Has(target))
                {
                    if (_healthAspect.Invincible.Has(target))
                    {
                        ref Invincible invincible = ref _healthAspect.Invincible.Get(target);
                        invincible.Counter = 0f;
                        World.DelEntity(eRequest);
                        continue;
                    }

                    ref Health targetHp = ref _healthAspect.Health.Get(target);

                    targetHp.Value = Math.Max(targetHp.Value - damage, 0);

                    if (targetHp.Value == 0)
                    {
                        _healthAspect.IsDeadTag.TryAdd(target);
                    }
                    else if (invincibilityDuration.HasValue)
                    {
                        ref Invincible invincible = ref _healthAspect.Invincible.Add(target);
                        invincible.Counter = 0f;
                        invincible.Duration = 0.5f; // TODO: убрать хардкод
                    }
                }

                World.DelEntity(eRequest);
            }
        }
    }
}