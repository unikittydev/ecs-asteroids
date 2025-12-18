using Asteroids.Physics;
using Asteroids.Player;
using Asteroids.Portal;
using Asteroids.Prefabs;
using Asteroids.Prefabs.Unity;
using Asteroids.Transform.Unity;
using Leopotam.EcsProto;

namespace Asteroids.Boot
{
    public class RootAspect : IProtoAspect
    {
        private ProtoWorld _world;
        private ProtoWorld _prefabWorld;

        private TransformWithReferenceAspect _transformAspect;
        private PrefabAspect _prefabAspect;
        private PrefabReferenceAspect m_prefabReferenceAspect;
        private PlayerAspect _playerAspect;
        private PhysicsBodyAspect _physicsBodyAspect;
        private PortalAspect _portalAspect;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            _transformAspect = new TransformWithReferenceAspect();
            _transformAspect.Init(_world);

            _prefabAspect = new PrefabAspect();
            _prefabAspect.Init(_world);

            m_prefabReferenceAspect = new PrefabReferenceAspect();
            m_prefabReferenceAspect.Init(_world);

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
            _prefabAspect.PostInit();
            m_prefabReferenceAspect.PostInit();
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
