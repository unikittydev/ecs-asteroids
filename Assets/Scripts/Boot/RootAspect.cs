using Asteroids.Player;
using Asteroids.Transform.Unity;
using Leopotam.EcsProto;

namespace Asteroids.Boot
{
    public class RootAspect : IProtoAspect
    {
        private ProtoWorld _world;
        private TransformWithReferenceAspect _transformAspect;
        private PlayerAspect _playerAspect;
        private PhysicsBodyAspect _physicsBodyAspect;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            _transformAspect = new TransformWithReferenceAspect();
            _transformAspect.Init(_world);

            _playerAspect = new PlayerAspect();
            _playerAspect.Init(_world);

            _physicsBodyAspect = new PhysicsBodyAspect();
            _physicsBodyAspect.Init(_world);
        }

        public void PostInit()
        {
            _transformAspect.PostInit();
            _playerAspect.PostInit();
            _physicsBodyAspect.PostInit();
        }

        public ProtoWorld World()
        {
            return _world;
        }
    }
}
