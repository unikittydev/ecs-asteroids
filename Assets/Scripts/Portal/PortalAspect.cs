using Leopotam.EcsProto;

namespace Asteroids.Portal
{
    public class PortalAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PortalId> PortalIds;
        [CreatePool] public ProtoPool<PortalBoundsAABB> PortalBounds;
        [CreatePool] public ProtoPool<Teleportable> Teleportables;
    }
}