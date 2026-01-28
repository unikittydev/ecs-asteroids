using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects.HealthSystem
{
    /// <summary>
    /// Система состояния неуязвимости.
    /// </summary>
    public class InvincibilitySystem : SystemBase
    {
        [GetAspect] private HealthAspect _healthAspect;

        private IProtoIt _it = ProtoIterator
            .Include<Invincible>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                ref Invincible invincible = ref _healthAspect.Invincible.Get(e);

                invincible.Counter += Time.DeltaTime;

                if (invincible.Counter >= invincible.Duration)
                {
                    _healthAspect.Invincible.Del(e);
                }
            }
        }
    }
}