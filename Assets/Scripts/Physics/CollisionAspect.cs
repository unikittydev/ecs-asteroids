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

        private IProtoIt _collisionBeginIt;
        private IProtoIt _collisionStayIt;
        private IProtoIt _collisionEndIt;

        public IProtoIt CollisionBeginIt => _collisionBeginIt;
        public IProtoIt CollisionStayIt => _collisionStayIt;
        public IProtoIt CollisionEndIt => _collisionEndIt;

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
            _collisionBeginIt = _world
                .Iterator()
                .Include<CollisionBeginEvent>()
                .Create();

            _collisionStayIt = _world
                .Iterator()
                .Include<CollisionStayEvent>()
                .Create();

            _collisionEndIt = _world
                .Iterator()
                .Include<CollisionEndEvent>()
                .Create();
        }

        public ProtoWorld World()
        {
            return _world;
        }

        public bool HasBeginCollisionEvent(in ProtoEntity e, out ProtoEntity other)
        {
            foreach (ProtoEntity eventEntity in _collisionBeginIt)
            {
                CollisionBeginEvent evt = CollisionBeginEvent.Get(eventEntity);
                if (e == evt.First || e == evt.Second)
                {
                    other = e == evt.First ? evt.Second : evt.First;
                    return true;
                }
            }

            other = default;
            return false;
        }
    }
}