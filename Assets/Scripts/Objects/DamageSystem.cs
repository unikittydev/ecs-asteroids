using System;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects
{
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
                DealDamageRequest req = _healthAspect.DealDamageRequests.Get(eRequest);

                if (_healthAspect.Health.Has(req.Target) && !_healthAspect.IsDeadTags.Has(req.Target))
                {
                    if (_healthAspect.Invincible.Has(req.Target))
                    {
                        ref Invincible invincible = ref _healthAspect.Invincible.Get(req.Target);
                        invincible.Counter = 0f;
                        _healthAspect.DealDamageRequests.Del(eRequest);
                        continue;
                    }

                    ref Health targetHp = ref _healthAspect.Health.Get(req.Target);

                    targetHp.Value = Math.Max(targetHp.Value - req.Damage, 0);

                    if (targetHp.Value == 0)
                    {
                        _healthAspect.IsDeadTags.TryAdd(req.Target);
                    }
                    else if (req.InvincibilityDuration.HasValue)
                    {
                        ref Invincible invincible = ref _healthAspect.Invincible.Add(req.Target);
                        invincible.Counter = 0f;
                        invincible.Duration = 0.5f; // TODO: убрать хардкод
                    }
                }

                _healthAspect.DealDamageRequests.Del(eRequest);
            }
        }
    }
}