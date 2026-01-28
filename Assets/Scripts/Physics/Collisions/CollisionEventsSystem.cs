using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    /// <summary>
    /// Система событий столкновений. Автоматически меняет begin/stay/end события.
    /// </summary>
    public class CollisionEventsSystem : SystemBase
    {
        [GetAspect] private CollisionAspect _collisionAspect;

        private IProtoIt _requestIt = ProtoIterator
            .Include<HandleCollisionEventsRequest>()
            .Create();
        private IProtoIt _collisionEndedBeginIt = ProtoIterator
            .Exclude<HandleCollisionEventsRequest>()
            .Include<CollisionBeginEvent>()
            .Create();
        private IProtoIt _collisionEndedStayIt = ProtoIterator
            .Exclude<HandleCollisionEventsRequest>()
            .Include<CollisionStayEvent>()
            .Create();
        private IProtoIt _collisionEndedIt = ProtoIterator
            .Exclude<HandleCollisionEventsRequest>()
            .Include<CollisionEndEvent>()
            .Create();

        protected override void Run()
        {
            // 1 & 2: Entities WITH HandleCollisionEventsRequest
            foreach (ProtoEntity e in _requestIt)
            {
                HandleCollisionEventsRequest req = _collisionAspect.HandleCollisionEventsRequest.Get(e);

                bool hasBegin = _collisionAspect.CollisionBeginEvent.Has(e);
                bool hasStay = _collisionAspect.CollisionStayEvent.Has(e);

                if (!hasBegin && !hasStay)
                {
                    // 1. Add collision begin event
                    ref CollisionBeginEvent beginEvent = ref _collisionAspect.CollisionBeginEvent.Add(e);
                    beginEvent.First = req.First;
                    beginEvent.Second = req.Second;
                }
                else if (hasBegin)
                {
                    // 2. Add collision stay event, remove begin if upgrading
                    _collisionAspect.CollisionBeginEvent.Del(e);

                    if (!hasStay)
                    {
                        ref CollisionStayEvent stayEvent = ref _collisionAspect.CollisionStayEvent.Add(e);
                        stayEvent.First = req.First;
                        stayEvent.Second = req.Second;
                    }
                }
            }

            // 4. END event lasts 1 frame. If no request & has end event, remove end and destroy
            foreach (ProtoEntity e in _collisionEndedIt)
            {
                World.DelEntity(e);
            }

            // 3. Entities WITHOUT HandleCollisionEventsRequest, but WITH Begin or Stay: add End
            // BEGIN => END for entities that lost request:
            foreach (ProtoEntity e in _collisionEndedBeginIt)
            {
                // 1. Add collision end event
                CollisionBeginEvent beginEvent = _collisionAspect.CollisionBeginEvent.Get(e);
                ref CollisionEndEvent endEvent = ref _collisionAspect.CollisionEndEvent.Add(e);
                endEvent.First = beginEvent.First;
                endEvent.Second = beginEvent.Second;

                _collisionAspect.CollisionBeginEvent.Del(e);
            }

            // STAY => END for entities that lost request:
            foreach (ProtoEntity e in _collisionEndedStayIt)
            {
                // 1. Add collision end event
                CollisionStayEvent stayEvent = _collisionAspect.CollisionStayEvent.Get(e);
                ref CollisionEndEvent endEvent = ref _collisionAspect.CollisionEndEvent.Add(e);
                endEvent.First = stayEvent.First;
                endEvent.Second = stayEvent.Second;

                _collisionAspect.CollisionStayEvent.Del(e);
            }
        }
    }
}