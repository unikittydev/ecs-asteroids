using Asteroids.Physics;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public class BulletMoveSystem : SystemBase
    {
        private TransformAspect _transformAspect;
        private PhysicsBodyAspect _physicsBodyAspect;
        private WeaponAspect _weaponAspect;

        private IProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _transformAspect = world.Aspect<TransformAspect>();
            _physicsBodyAspect = world.Aspect<PhysicsBodyAspect>();
            _weaponAspect = world.Aspect<WeaponAspect>();

            _it = world
                .Iterator()
                .Include<Bullet, InitializeBulletRequest, Rotation, Velocity>()
                .Create();
        }

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                Bullet bullet = _weaponAspect.Bullets.Get(e);
                Rotation rotation = _transformAspect.Rotations.Get(e);
                ref Velocity velocity = ref _physicsBodyAspect.Velocities.Get(e);

                Vector2 forward = VectorUtils.ForwardVector(rotation.Radians);
                velocity.Value = forward * bullet.InitialSpeed;

                _weaponAspect.InitializeBulletRequests.Del(e);
            }
        }
    }
}