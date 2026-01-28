using Asteroids.Objects.HealthSystem;
using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    /// <summary>
    /// Система урона лазера.
    /// </summary>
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
                    ProtoEntity source = e;
                    if (_entityAspect.Owner.Has(e))
                    {
                        source = _entityAspect.Owner.Get(e).Value;
                    }

                    ProtoEntity eRequest = World.NewEntity();
                    _healthAspect.AddDealDamageRequest(eRequest, source, other, laser.Damage);
                }
            }
        }
    }
}