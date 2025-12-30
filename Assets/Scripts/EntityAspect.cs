using Leopotam.EcsProto;

namespace Asteroids
{
    public class EntityAspect : AspectBase
    {
        [CreatePool] public ProtoPool<DestroyEntityRequest> DestroyRequests;
    }
}
