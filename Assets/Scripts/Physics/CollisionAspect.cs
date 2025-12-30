using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public class CollisionAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<HandleCollisionEventsRequest> HandleCollisionsRequest;
        public ProtoPool<CollisionBeginEvent> CollisionBeginEvent;
        public ProtoPool<CollisionStayEvent> CollisionStayEvent;
        public ProtoPool<CollisionEndEvent> CollisionEndEvent;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            HandleCollisionsRequest = world.CreateAndAddPool<HandleCollisionEventsRequest>();
            CollisionBeginEvent = world.CreateAndAddPool<CollisionBeginEvent>();
            CollisionStayEvent = world.CreateAndAddPool<CollisionStayEvent>();
            CollisionEndEvent = world.CreateAndAddPool<CollisionEndEvent>();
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