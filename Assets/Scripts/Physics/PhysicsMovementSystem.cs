using Asteroids.Time;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public class PhysicsMovementSystem : SystemBase
    {
        private TransformAspect _transforms;
        private PhysicsBodyAspect _physicsBodies;

        private ProtoIt _it;

        private ITimeService _time;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _transforms = world.Aspect<TransformAspect>();
            _physicsBodies = world.Aspect<PhysicsBodyAspect>();

            _it = new ProtoIt(new[] { typeof(Position), typeof(Rotation), typeof(Velocity), typeof(Torque) });
            _it.Init(world);

            _time = systems.GetService<ITimeService>();
        }

        protected override void Run()
        {
            float dt = _time.FixedDeltaTime;

            foreach (ProtoEntity e in _it)
            {
                ref Position position = ref _transforms.Positions.Get(e);
                ref Rotation rotation = ref _transforms.Rotations.Get(e);
                ref Velocity velocity = ref _physicsBodies.Velocities.Get(e);
                ref Torque torque = ref _physicsBodies.Torques.Get(e);

                position.X += velocity.X * dt;
                position.Y += velocity.Y * dt;

                rotation.Radians += torque.RadiansPerSecond * dt;
            }
        }
    }
}