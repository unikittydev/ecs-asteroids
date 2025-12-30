using Asteroids.Objects;
using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public class BulletCollisionSystem : SystemBase
    {
        private ProtoWorld _world;

        private EntityAspect _entityAspect;
        private CollisionAspect _collisionAspect;
        private WeaponAspect _weaponAspect;

        private IProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            _world = systems.World();

            _entityAspect = _world.Aspect<EntityAspect>();
            _collisionAspect = _world.Aspect<CollisionAspect>();
            _weaponAspect = _world.Aspect<WeaponAspect>();

            _it = _world
                .Iterator()
                .Include<Bullet>()
                .Create();
        }

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                Bullet bullet = _weaponAspect.Bullets.Get(e);

                if (_collisionAspect.HasBeginCollisionEvent(e, out ProtoEntity other))
                {
                    DestroyEntityRequest request = new()
                    {
                        EntityToDestroy = e
                    };
                    _entityAspect.DestroyRequests.Add(e) = request;

                    _world.NewEntityWithComponents((ProtoEntity e, ref DealDamageRequest req) =>
                    {
                        // TODO: Source - игрок, а не пуля
                        req.Source = e;
                        req.Target = other;
                        req.Damage = bullet.Damage;
                    });
                }
            }
        }
    }
}