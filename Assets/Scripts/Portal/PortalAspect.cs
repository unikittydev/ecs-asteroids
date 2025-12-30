using Leopotam.EcsProto;

namespace Asteroids.Portal
{
    public class PortalAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PortalBoundsAABB> Portals;
        [CreatePool] public ProtoPool<TeleportableTag> TeleportableTags;
    }
}