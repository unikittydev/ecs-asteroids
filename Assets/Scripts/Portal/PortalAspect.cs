using Leopotam.EcsProto;

namespace Asteroids.Portal
{
    /// <summary>
    /// Аспект порталов.
    /// </summary>
    public class PortalAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PortalId> PortalIds;
        [CreatePool] public ProtoPool<PortalAABB> PortalBounds;
        [CreatePool] public ProtoPool<Teleportable> Teleportables;
    }
}