using Asteroids.Physics;
using Asteroids.Player;
using Asteroids.Portal;
using Asteroids.Transform;
using Asteroids.Transform.Unity;
using Leopotam.EcsProto;

namespace Asteroids.Boot
{
    public class RootAspect : IProtoAspect
    {
        private ProtoWorld _world;

        private TransformWithReferenceAspect _transformAspect;
        private CloneUnityObjectAspect _cloneObjectAspect;
        private PlayerAspect _playerAspect;
        private PhysicsBodyAspect _physicsBodyAspect;
        private PortalAspect _portalAspect;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            _transformAspect = new TransformWithReferenceAspect();
            _transformAspect.Init(_world);

            _cloneObjectAspect = new CloneUnityObjectAspect();
            _cloneObjectAspect.Init(_world);

            _playerAspect = new PlayerAspect();
            _playerAspect.Init(_world);

            _physicsBodyAspect = new PhysicsBodyAspect();
            _physicsBodyAspect.Init(_world);

            _portalAspect = new PortalAspect();
            _portalAspect.Init(_world);
        }

        public void PostInit()
        {
            _transformAspect.PostInit();
            _playerAspect.PostInit();
            _physicsBodyAspect.PostInit();
            _portalAspect.PostInit();
        }

        public ProtoWorld World()
        {
            return _world;
        }
    }
}
