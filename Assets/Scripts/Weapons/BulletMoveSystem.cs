using Asteroids.Physics;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    /// <summary>
    /// Система движения пуль. Задаёт им скорость только один раз, дальше они летят по инерции.
    /// </summary>
    public class BulletMoveSystem : SystemBase
    {
        [GetAspect] private TransformAspect _transformAspect;
        [GetAspect] private PhysicsAspect _physicsAspect;
        [GetAspect] private WeaponAspect _weaponAspect;

        private IProtoIt _it = ProtoIterator
            .Include<Bullet, InitializeBulletRequest, Rotation, Velocity>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                Bullet bullet = _weaponAspect.Bullets.Get(e);
                Rotation rotation = _transformAspect.Rotations.Get(e);
                ref Velocity velocity = ref _physicsAspect.Velocities.Get(e);

                Vector2 forward = VectorUtils.ForwardVector(rotation.Radians);
                velocity.Value = forward * bullet.InitialSpeed;

                _weaponAspect.InitializeBulletRequests.Del(e);
            }
        }
    }
}