using Asteroids.Objects;
using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public class LaserLifetimeSystem : SystemBase
    {
        [GetAspect] private WeaponAspect _weaponAspect;
        [GetAspect] private HealthAspect _healthAspect;
        [GetAspect] private CollisionAspect _collisionAspect;
        [GetAspect] private EntityAspect _entityAspect;

        private IProtoIt _it = ProtoIterator
            .Include<Laser>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                ref Laser laser = ref _weaponAspect.Lasers.Get(e);

                laser.Counter += Time.DeltaTime;

                if (laser.Counter >= laser.Lifetime)
                {
                    ref DestroyEntityRequest req = ref _entityAspect.DestroyRequests.Add(e);
                    req.EntityToDestroy = e;
                }
            }
        }

        private void HandleDamage(in ProtoEntity e, in Laser laser)
        {
            if (_collisionAspect.CollisionBeginEvent.Has(e))
            {
                CollisionBeginEvent evt = _collisionAspect.CollisionBeginEvent.Get(e);
                ProtoEntity other = evt.First == e ? evt.Second : evt.First;

                ref DealDamageRequest req = ref _healthAspect.DealDamageRequests.Add(e);
                req.Target = other;
                req.Source = e;
                req.Damage = laser.Damage;
            }
        }
    }
}