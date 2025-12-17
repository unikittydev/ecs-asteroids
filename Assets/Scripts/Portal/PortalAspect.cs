using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Portal
{
    public class PortalAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<PortalBoundsAABB> Portals;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            Portals = _world.CreateAndAddPool<PortalBoundsAABB>(1);
            _world.CreateAndAddPool<TeleportableTag>();
        }

        public void PostInit()
        {

        }

        public ProtoWorld World()
        {
            return _world;
        }
    }
}