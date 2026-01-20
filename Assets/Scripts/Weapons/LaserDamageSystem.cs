using Asteroids.Objects;
using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public class LaserDamageSystem : SystemBase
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

                if (_collisionAspect.HasBeginCollisionEvent(e, out ProtoEntity other))
                {
                    ref DealDamageRequest req = ref _healthAspect.DealDamageRequests.Add(e);
                    req.Target = other;
                    req.Source = e;
                    req.Damage = laser.Damage;
                }
            }
        }
    }
}