using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Aliens
{
    /// <summary>
    /// Система передвижения летающих тарелок.
    /// </summary>
    public class AlienMovementSystem : SystemBase
    {
        [GetAspect] private AlienAspect _alienAspect;
        [GetAspect] private PhysicsAspect _physicsAspect;

        private IProtoIt _it = ProtoIterator
            .Include<AlienTag, AlienMovement, Velocity>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                AlienMovement movement = _alienAspect.AlienMovement.Get(e);
                ref Velocity velocity = ref _physicsAspect.Velocities.Get(e);

                float currVelocityMagnitude = VectorUtils.Magnitude(velocity.Value);
                float desiredVelocityMagnitude = VectorUtils.Magnitude(movement.DesiredVelocity);

                Vector2 currVelocityDir =  VectorUtils.NormalizeSafe(velocity.Value);
                Vector2 desiredVelocityDir = VectorUtils.NormalizeSafe(movement.DesiredVelocity);

                float t = Time.FixedDeltaTime * movement.EaseSpeed;
                velocity.Value = VectorUtils.RotateTowards(currVelocityDir, desiredVelocityDir, t) * MathUtils.Lerp(currVelocityMagnitude, desiredVelocityMagnitude, t);
            }
        }
    }
}