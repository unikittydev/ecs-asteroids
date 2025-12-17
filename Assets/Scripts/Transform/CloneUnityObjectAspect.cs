using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Transform
{
    public class CloneUnityObjectAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<NeedsToCloneUnityObject> CloneInfo;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            CloneInfo = _world.CreateAndAddPool<NeedsToCloneUnityObject>();
            _world.CreateAndAddPool<HasReferenceToUnityObjectTag>();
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