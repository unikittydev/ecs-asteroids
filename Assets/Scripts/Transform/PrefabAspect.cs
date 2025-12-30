using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Prefabs
{
    public class PrefabAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<InstantiatePrefabRequest> InstantiateRequests;
        public ProtoPool<SetTransformRequest> SetTransformRequests;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            InstantiateRequests = _world.CreateAndAddPool<InstantiatePrefabRequest>();
            SetTransformRequests = _world.CreateAndAddPool<SetTransformRequest>();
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