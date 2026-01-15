using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public class PhysicsBodyAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PhysicsBody> Bodies;
        [CreatePool] public ProtoPool<Velocity> Velocities;
        [CreatePool] public ProtoPool<Torque> Torques;
        [CreatePool] public ProtoPool<SetVelocitiesRequest> SetVelocitiesRequests;
    }
}