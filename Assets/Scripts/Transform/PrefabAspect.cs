using Leopotam.EcsProto;

namespace Asteroids.Prefabs
{
    public class PrefabAspect : AspectBase
    {
        [CreatePool] public ProtoPool<InstantiatePrefabRequest> InstantiateRequests;
        [CreatePool] public ProtoPool<SetTransformRequest> SetTransformRequests;
    }
}