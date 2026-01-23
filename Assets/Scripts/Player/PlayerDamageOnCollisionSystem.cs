using Asteroids.Objects;
using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    public class PlayerDamageOnCollisionSystem : SystemBase
    {
        [GetAspect] private CollisionAspect _collisionAspect;
        [GetAspect] private PhysicsBodyAspect _physicsAspect;
        [GetAspect] private ObjectsAspect _objectAspect;
        [GetAspect] private HealthAspect _healthAspect;

        private IProtoIt _it = ProtoIterator
            .Include<PlayerTag, Health, Velocity>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                if (_collisionAspect.HasBeginCollisionEvent(e, out ProtoEntity other))
                {
                    if (!_objectAspect.ObstacleTag.Has(other))
                    {
                        continue;
                    }

                    World.NewEntityWithComponents((ref DealDamageRequest damageRequest) =>
                    {
                        damageRequest.Damage = 1;
                        damageRequest.Source = other;
                        damageRequest.Target = e;
                        damageRequest.InvincibilityDuration = 0.5f; // TODO: добавить компонент игроку
                    });
                }
            }
        }
    }
}