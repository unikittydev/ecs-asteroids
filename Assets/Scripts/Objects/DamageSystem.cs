using System;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class DamageSystem : SystemBase
    {
        private HealthAspect _healthAspect;

        private IProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _healthAspect = world.Aspect<HealthAspect>();

            _it = world
                .Iterator()
                .Include<DealDamageRequest>()
                .Create();
        }

        protected override void Run()
        {
            foreach (ProtoEntity eRequest in _it)
            {
                DealDamageRequest req = _healthAspect.DealDamageRequests.Get(eRequest);

                if (_healthAspect.Health.Has(req.Target))
                {
                    ref Health targetHp = ref _healthAspect.Health.Get(req.Target);

                    targetHp.Value = Math.Max(targetHp.Value - req.Damage, 0);

                    if (targetHp.Value == 0)
                    {
                        _healthAspect.IsDeadTags.TryAdd(req.Target);
                    }
                }

                _healthAspect.DealDamageRequests.Del(eRequest);
            }
        }
    }
}