using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public struct CollisionStayEvent
    {
        public ProtoEntity First;
        public ProtoEntity Second;
    }
}