using Leopotam.EcsProto;

namespace Asteroids.Prefabs
{
    /// <summary>
    /// Запрос на инстанцирование префаба.
    /// </summary>
    public struct InstantiatePrefabRequest
    {
        public ProtoEntity Prefab;
    }
}