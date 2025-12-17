using Asteroids.Physics;
using Asteroids.Time;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    public class PlayerMovementSystem : SystemBase
    {
        private PlayerAspect _playerAspect;
        private TransformAspect _transformAspect;
        private PhysicsBodyAspect _physicsBodyAspect;

        private ProtoIt _it;

        private ITimeService _time;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _playerAspect = world.Aspect<PlayerAspect>();
            _transformAspect = world.Aspect<TransformAspect>();
            _physicsBodyAspect = world.Aspect<PhysicsBodyAspect>();

            _it = new ProtoIt(new[] { typeof(PlayerTag), typeof(PlayerInput), typeof(Rotation), typeof(PlayerMovementSpeed), typeof(Velocity), typeof(Torque) });
            _it.Init(world);

            _time = systems.GetService<ITimeService>();
        }

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                float dt = _time.FixedDeltaTime;

                ref PlayerInput input = ref _playerAspect.PlayersInput.Get(e);
                ref Rotation rotation = ref _transformAspect.Rotations.Get(e);
                ref PlayerMovementSpeed speed = ref _playerAspect.PlayersSpeed.Get(e);
                ref Velocity velocity = ref _physicsBodyAspect.Velocities.Get(e);
                ref Torque torque = ref _physicsBodyAspect.Torques.Get(e);

                (float velocityDeltaX, float velocityDeltaY) = VectorUtils.ForwardVector(rotation.Radians);

                velocityDeltaX *= speed.ForwardSpeed * dt * input.Forward;
                velocityDeltaY *= speed.ForwardSpeed * dt * input.Forward;

                velocity.X += velocityDeltaX;
                velocity.Y += velocityDeltaY;

                (velocity.X, velocity.Y) = VectorUtils.Clamp(velocity.X, velocity.Y, speed.MaxForwardSpeed);

                float torqueDelta = speed.RotationSpeed * dt * input.Rotation;
                torque.RadiansPerSecond = MathUtils.Clamp(torque.RadiansPerSecond + torqueDelta, -speed.MaxRotationSpeed, speed.MaxRotationSpeed);
            }
        }
    }
}