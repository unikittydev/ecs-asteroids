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

        public IProtoIt CollisionBeginIt { get; } = new IteratorBuilder().Include<CollisionBeginEvent>().CreateNew();
        public IProtoIt CollisionStayIt { get; } = new IteratorBuilder().Include<CollisionStayEvent>().CreateNew();
        public IProtoIt CollisionEndIt { get; } = new IteratorBuilder().Include<CollisionEndEvent>().CreateNew();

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