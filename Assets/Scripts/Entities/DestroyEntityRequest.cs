using Leopotam.EcsProto;

namespace Asteroids
{
    /// <summary>
    /// Запрос на уничтожение сущности.
    /// </summary>
    public struct DestroyEntityRequest
    {
        public ProtoEntity EntityToDestroy;
    }
}