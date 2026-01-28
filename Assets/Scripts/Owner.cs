using Leopotam.EcsProto;

namespace Asteroids
{
    /// <summary>
    /// Владелец данной сущности.
    /// Пока используется только при нанесении урона как источник урона, но м.б. использоваться где-то ещё.
    /// </summary>
    public struct Owner
    {
        public ProtoEntity Value;
    }
}

