using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    /// <summary>
    /// Событие продолжения столкновения в цикле FixedUpdate. Появляется на следующий кадр после начала и остаётся до тех пор, пока столкновение не прекратится и не перейдёт в end.
    /// </summary>
    public struct CollisionStayEvent
    {
        public ProtoEntity First;
        public ProtoEntity Second;
    }
}