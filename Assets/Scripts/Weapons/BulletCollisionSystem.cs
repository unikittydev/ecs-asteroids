using Asteroids.Objects.HealthSystem;
using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    /// <summary>
    /// Система столкновения с пулями.
    /// </summary>
    public class BulletCollisionSystem : SystemBase
    {
        [GetAspect] private EntityAspect _entityAspect;
        [GetAspect] private CollisionAspect _collisionAspect;
        [GetAspect] private WeaponAspect _weaponAspect;
        [GetAspect] private HealthAspect _healthAspect;

        private IProtoIt _it = ProtoIterator.Include<Bullet>().Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                Bullet bullet = _weaponAspect.Bullet.Get(e);

                if (_collisionAspect.HasBeginCollisionEvent(e, out ProtoEntity other))
                {
                    DestroyEntityRequest request = new()
                    {
                        EntityToDestroy = e
                    };
                    _entityAspect.DestroyEntityRequest.Add(e) = request;

                    ProtoEntity source = e;
                    if (_entityAspect.Owner.Has(e))
                    {
                        source = _entityAspect.Owner.Get(e).Value;
                    }

                    ProtoEntity eRequest = World.NewEntity();
                    _healthAspect.AddDealDamageRequest(eRequest, source, other, bullet.Damage);
                }
            }
        }
    }
}