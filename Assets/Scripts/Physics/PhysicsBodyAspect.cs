using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public class PhysicsBodyAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PhysicsBody> Bodies;
        [CreatePool] public ProtoPool<CircleCollider> Colliders;
        [CreatePool] public ProtoPool<BoxTrigger> Triggers;
        [CreatePool] public ProtoPool<Velocity> Velocities;
        [CreatePool] public ProtoPool<Torque> Torques;
        [CreatePool] public ProtoPool<SetVelocitiesRequest> SetVelocitiesRequests;
    }
}