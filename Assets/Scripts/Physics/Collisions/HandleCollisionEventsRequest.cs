using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    /// <summary>
    /// Запрос от системы столкновений на обработку событий.
    /// </summary>
    internal struct HandleCollisionEventsRequest
    {
        public ProtoEntity First;
        public ProtoEntity Second;
    }
}