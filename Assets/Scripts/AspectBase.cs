using Leopotam.EcsProto;

namespace Asteroids
{
    public abstract class AspectBase : IProtoAspect
    {
        private ProtoWorld _world;

        protected ProtoWorld World => _world;

        void IProtoAspect.Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            InitializerUtils.InitPools(this, _world);
            InitializerUtils.CreateAndInitChildAspects(this, _world);

            Init();
        }

        void IProtoAspect.PostInit()
        {
            InitializerUtils.InitIterators(this, _world);
            InitializerUtils.PostInitChildAspects(this, _world);

            PostInit();
        }

        ProtoWorld IProtoAspect.World()
        {
            return _world;
        }

        protected virtual void Init()
        {
        }

        protected virtual void PostInit()
        {
        }
    }
}