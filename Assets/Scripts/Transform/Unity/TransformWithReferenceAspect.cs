using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Transform.Unity
{
    public class TransformWithReferenceAspect : IProtoAspect
    {
        private ProtoWorld _world;

        private TransformAspect _aspect;
        private ProtoPool<TransformReference> _transforms;

        public ProtoPool<TransformReference> Transforms => _transforms;
        public ProtoPool<Position> Positions => _aspect.Positions;
        public ProtoPool<Rotation> Rotations => _aspect.Rotations;

        public void Init(ProtoWorld world)
        {
            _world = world;
            world.AddAspect(this);

            _aspect = new TransformAspect();
            _aspect.Init(world);

            _transforms = world.CreateAndAddPool<TransformReference>();
        }

        public void PostInit()
        {
            _aspect.PostInit();
        }

        public ProtoWorld World()
        {
            return _world;
        }
    }
}
