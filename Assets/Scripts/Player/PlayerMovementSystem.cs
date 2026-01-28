using System;
using Asteroids.Objects.HealthSystem;
using Asteroids.Physics;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    /// <summary>
    /// Система передвижения игрока.
    /// </summary>
    public class PlayerMovementSystem : SystemBase
    {
        [GetAspect] private PlayerAspect _playerAspect;
        [GetAspect] private TransformAspect _transformAspect;
        [GetAspect] private PhysicsAspect _physicsAspect;

        private IProtoIt _it = ProtoIterator
            .Include<PlayerTag, PlayerInput, Rotation, PlayerMovementSpeed, Velocity, Torque>()
            .Exclude<IsDeadTag>()
            .Create();

        protected override void Run()
        {
            float dt = Time.FixedDeltaTime;

            foreach (ProtoEntity e in _it)
            {
                ref PlayerInput input = ref _playerAspect.PlayersInput.Get(e);
                ref Rotation rotation = ref _transformAspect.Rotations.Get(e);
                ref PlayerMovementSpeed speed = ref _playerAspect.PlayersSpeed.Get(e);
                ref Velocity velocity = ref _physicsAspect.Velocities.Get(e);
                ref Torque torque = ref _physicsAspect.Torques.Get(e);

                // Корабль движется только вперёд.
                float forwardMove = MathF.Max(0f, input.Forward);

                Vector2 velocityDelta = VectorUtils.ForwardVector(rotation.Radians) * speed.ForwardSpeed * dt * forwardMove;

                velocity.Value = VectorUtils.Clamp(velocity.Value + velocityDelta, speed.MaxForwardSpeed);

                float torqueDelta = speed.RotationSpeed * dt * input.Rotation;
                torque.RadiansPerSecond = MathUtils.Clamp(torque.RadiansPerSecond + torqueDelta, -speed.MaxRotationSpeed, speed.MaxRotationSpeed);
            }
        }
    }
}