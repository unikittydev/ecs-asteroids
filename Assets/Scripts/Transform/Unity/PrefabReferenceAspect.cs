using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Prefabs.Unity
{
    public class PrefabReferenceAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<PrefabReference> Prefabs;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            Prefabs = _world.CreateAndAddPool<PrefabReference>();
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