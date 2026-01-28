using Asteroids.Objects;
using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    /// <summary>
    /// Система получения урона игроком при столкновениях.
    /// </summary>
    public class PlayerDamageOnCollisionSystem : SystemBase
    {
        [GetAspect] private CollisionAspect _collisionAspect;
        [GetAspect] private PhysicsAspect _physicsAspect;
        [GetAspect] private ObstacleAspect m_obstacleAspect;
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
                    if (!m_obstacleAspect.ObstacleTag.Has(other))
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