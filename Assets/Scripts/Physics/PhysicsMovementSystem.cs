using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    /// <summary>
    /// Система движения объектов по физике.
    /// </summary>
    public class PhysicsMovementSystem : SystemBase
    {
        [GetAspect] private TransformAspect _transformAspect;
        [GetAspect] private PhysicsAspect _physicsAspect;

        private IProtoIt _it = ProtoIterator
            .Include<Position, Rotation, Velocity, Torque>()
            .Create();

        protected override void Run()
        {
            float dt = Time.FixedDeltaTime;

            foreach (ProtoEntity e in _it)
            {
                ref Position position = ref _transformAspect.Positions.Get(e);
                ref Rotation rotation = ref _transformAspect.Rotations.Get(e);
                ref Velocity velocity = ref _physicsAspect.Velocities.Get(e);
                ref Torque torque = ref _physicsAspect.Torques.Get(e);

                position.Value += velocity.Value * dt;
                rotation.Radians += torque.RadiansPerSecond * dt;
            }
        }
    }
}