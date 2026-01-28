using Leopotam.EcsProto;

namespace Asteroids.Portal
{
    /// <summary>
    /// Аспект порталов.
    /// </summary>
    public class PortalAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PortalId> PortalId;
        [CreatePool] public ProtoPool<PortalAABB> PortalAABB;
        [CreatePool] public ProtoPool<Teleportable> Teleportable;
    }
}