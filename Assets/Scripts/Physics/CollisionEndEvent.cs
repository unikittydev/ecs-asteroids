using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    /// <summary>
    /// Событие завершения столкновения. Длится 1 кадр в цикле FixedUpdate.
    /// </summary>
    public struct CollisionEndEvent
    {
        public ProtoEntity First;
        public ProtoEntity Second;
    }
}