using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Prefabs
{
    public class PrefabAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<InstantiatePrefabRequest> Requests;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            Requests = _world.CreateAndAddPool<InstantiatePrefabRequest>();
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