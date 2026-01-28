using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    /// <summary>
    /// Событие начала столкновения. Длится 1 кадр в цикле FixedUpdate.
    /// </summary>
    public struct CollisionBeginEvent
    {
        public ProtoEntity First;
        public ProtoEntity Second;
    }
}