using Leopotam.EcsProto;

namespace Asteroids
{
    /// <summary>
    /// Запрос на установление владельца при создании префаба.
    /// </summary>
    public struct SetOwnerRequest
    {
        public ProtoEntity Owner;
    }
}

