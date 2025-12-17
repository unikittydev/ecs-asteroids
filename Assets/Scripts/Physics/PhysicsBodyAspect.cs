using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public class PhysicsBodyAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<PhysicsBody> Bodies;
        public ProtoPool<Velocity> Velocities;
        public ProtoPool<Torque> Torques;


        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            Bodies = _world.CreateAndAddPool<PhysicsBody>();
            Velocities = _world.CreateAndAddPool<Velocity>();
            Torques = _world.CreateAndAddPool<Torque>();
        }

        public void PostInit()
        {
        }

        public ProtoWorld World()
        {
            return _world;
        }
    }
}