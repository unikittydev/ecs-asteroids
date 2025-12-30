using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public class BulletCollisionSystem : SystemBase
    {
        private EntityAspect _entityAspect;
        private CollisionAspect _collisionAspect;
        private WeaponAspect _weaponAspect;

        private IProtoIt _it;
        private IProtoIt _collisionIt;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _entityAspect = world.Aspect<EntityAspect>();
            _collisionAspect = world.Aspect<CollisionAspect>();
            _weaponAspect = world.Aspect<WeaponAspect>();

            _it = world
                .Iterator()
                .Include<Bullet>()
                .Create();

            _collisionIt = world
                .Iterator()
                .Include<CollisionBeginEvent>()
                .Create();
        }

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                Bullet bullet = _weaponAspect.Bullets.Get(e);

                if (HasBeginCollisionEvent(e))
                {
                    DestroyEntityRequest request = new()
                    {
                        EntityToDestroy = e
                    };
                    _entityAspect.DestroyRequests.Add(e) = request;

                    // deal damage
                }
            }
        }

        private bool HasBeginCollisionEvent(in ProtoEntity e)
        {
            foreach (ProtoEntity eventEntity in _collisionIt)
            {
                CollisionBeginEvent evt = _collisionAspect.CollisionBeginEvent.Get(eventEntity);
                if (e == evt.First || e == evt.Second)
                {
                    return true;
                }
            }

            return false;
        }
    }
}