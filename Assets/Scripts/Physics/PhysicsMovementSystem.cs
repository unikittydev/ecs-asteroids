using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public class PhysicsMovementSystem : SystemBase
    {
        private TransformAspect _transforms;
        private PhysicsBodyAspect _physicsBodies;

        private IProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _transforms = world.Aspect<TransformAspect>();
            _physicsBodies = world.Aspect<PhysicsBodyAspect>();

            _it = world
                .Iterator()
                .Include<Position, Rotation, Velocity, Torque>()
                .Create();
        }

        protected override void Run()
        {
            float dt = Time.FixedDeltaTime;

            foreach (ProtoEntity e in _it)
            {
                ref Position position = ref _transforms.Positions.Get(e);
                ref Rotation rotation = ref _transforms.Rotations.Get(e);
                ref Velocity velocity = ref _physicsBodies.Velocities.Get(e);
                ref Torque torque = ref _physicsBodies.Torques.Get(e);

                position.Value += velocity.Value * dt;
                rotation.Radians += torque.RadiansPerSecond * dt;
            }
        }
    }
}