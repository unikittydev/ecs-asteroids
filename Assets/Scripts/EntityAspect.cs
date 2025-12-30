using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids
{
    public class EntityAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<DestroyEntityRequest> DestroyRequests;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            DestroyRequests = _world.CreateAndAddPool<DestroyEntityRequest>();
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
