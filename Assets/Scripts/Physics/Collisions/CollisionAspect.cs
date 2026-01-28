using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    /// <summary>
    /// Аспект коллизий.
    /// </summary>
    public class CollisionAspect : AspectBase
    {
        [CreatePool] internal ProtoPool<HandleCollisionEventsRequest> HandleCollisionEventsRequest;
        [CreatePool] public ProtoPool<CollisionBeginEvent> CollisionBeginEvent;
        [CreatePool] public ProtoPool<CollisionStayEvent> CollisionStayEvent;
        [CreatePool] public ProtoPool<CollisionEndEvent> CollisionEndEvent;

        /// <summary>
        /// Итерирует все begin события в этом кадре.
        /// </summary>
        public IProtoIt CollisionBeginIt { get; } = ProtoIterator.Include<CollisionBeginEvent>().Create();
        /// <summary>
        /// Итерирует все stay события в этом кадре.
        /// </summary>
        public IProtoIt CollisionStayIt { get; } = ProtoIterator.Include<CollisionStayEvent>().Create();
        /// <summary>
        /// Итерирует все end события в этом кадре.
        /// </summary>
        public IProtoIt CollisionEndIt { get; } = ProtoIterator.Include<CollisionEndEvent>().Create();

        /// <summary>
        /// Есть ли в этом кадре событие начала столкновения с сущностью e?
        /// </summary>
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