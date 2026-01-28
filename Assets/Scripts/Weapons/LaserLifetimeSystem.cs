using Asteroids.Objects.HealthSystem;
using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    /// <summary>
    /// Система жизни лазера.
    /// </summary>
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
                ref Laser laser = ref _weaponAspect.Laser.Get(e);

                laser.Counter += Time.DeltaTime;

                if (laser.Counter >= laser.Lifetime)
                {
                    ref DestroyEntityRequest req = ref _entityAspect.DestroyEntityRequest.Add(e);
                    req.EntityToDestroy = e;
                }
            }
        }
    }
}