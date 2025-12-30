using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public class CollisionAspect : AspectBase
    {
        [CreatePool] public ProtoPool<HandleCollisionEventsRequest> HandleCollisionsRequest;
        [CreatePool] public ProtoPool<CollisionBeginEvent> CollisionBeginEvent;
        [CreatePool] public ProtoPool<CollisionStayEvent> CollisionStayEvent;
        [CreatePool] public ProtoPool<CollisionEndEvent> CollisionEndEvent;

        public IProtoIt CollisionBeginIt { get; } = ProtoIterator.Include<CollisionBeginEvent>().Create();
        public IProtoIt CollisionStayIt { get; } = ProtoIterator.Include<CollisionStayEvent>().Create();
        public IProtoIt CollisionEndIt { get; } = ProtoIterator.Include<CollisionEndEvent>().Create();

        public bool HasBeginCollisionEvent(in ProtoEntity e, out ProtoEntity other)
        {
            foreach (ProtoEntity eventEntity in CollisionBeginIt)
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