using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public struct HandleCollisionEventsRequest
    {
        public ProtoEntity First;
        public ProtoEntity Second;
    }

    public struct CollisionEndEvent
    {
        public ProtoEntity First;
        public ProtoEntity Second;
    }
}