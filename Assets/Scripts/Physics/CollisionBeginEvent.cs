using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public struct CollisionBeginEvent
    {
        public ProtoEntity First;
        public ProtoEntity Second;
    }
}