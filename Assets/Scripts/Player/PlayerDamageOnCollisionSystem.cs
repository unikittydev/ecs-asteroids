using Asteroids.Objects;
using Asteroids.Objects.HealthSystem;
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
        [GetAspect] private ObstacleAspect _obstacleAspect;
        [GetAspect] private HealthAspect _healthAspect;
        [GetAspect] private PlayerAspect _playerAspect;

        private IProtoIt _it = ProtoIterator
            .Include<PlayerTag, PlayerDamageOnCollision, Health, Velocity>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                if (_collisionAspect.HasBeginCollisionEvent(e, out ProtoEntity other))
                {
                    if (!_obstacleAspect.ObstacleTag.Has(other))
                    {
                        continue;
                    }

                    PlayerDamageOnCollision playerDamage = _playerAspect.PlayerDamageOnCollision.Get(e);

                    World.NewEntityWithComponents((ref DealDamageRequest damageRequest) =>
                    {
                        damageRequest.Damage = playerDamage.Damage;
                        damageRequest.Source = other;
                        damageRequest.Target = e;
                        damageRequest.InvincibilityDuration = playerDamage.InvincibilityDuration;
                    });
                }
            }
        }
    }
}