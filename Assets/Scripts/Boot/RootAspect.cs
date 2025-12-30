using Asteroids.Objects;
using Asteroids.Physics;
using Asteroids.Player;
using Asteroids.Portal;
using Asteroids.Prefabs;
using Asteroids.Prefabs.Unity;
using Asteroids.Transform.Unity;
using Asteroids.Weapons;
using Leopotam.EcsProto;

namespace Asteroids.Boot
{
    public class RootAspect : IProtoAspect
    {
        private ProtoWorld _world;
        private ProtoWorld _prefabWorld;

        private EntityAspect _entityAspect;
        private TransformWithReferenceAspect _transformAspect;
        private PrefabAspect _prefabAspect;
        private PrefabReferenceAspect _prefabReferenceAspect;
        private PlayerAspect _playerAspect;
        private PhysicsBodyAspect _physicsBodyAspect;
        private CollisionAspect _collisionAspect;
        private PortalAspect _portalAspect;
        private WeaponAspect _weaponAspect;
        private HealthAspect _healthAspect;
        private AsteroidAspect _asteroidAspect;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            _entityAspect = new EntityAspect();
            _entityAspect.Init(_world);

            _transformAspect = new TransformWithReferenceAspect();
            _transformAspect.Init(_world);

            _prefabAspect = new PrefabAspect();
            _prefabAspect.Init(_world);

            _prefabReferenceAspect = new PrefabReferenceAspect();
            _prefabReferenceAspect.Init(_world);

            _playerAspect = new PlayerAspect();
            _playerAspect.Init(_world);

            _collisionAspect = new CollisionAspect();
            _collisionAspect.Init(_world);

            _physicsBodyAspect = new PhysicsBodyAspect();
            _physicsBodyAspect.Init(_world);

            _portalAspect = new PortalAspect();
            _portalAspect.Init(_world);

            _weaponAspect = new WeaponAspect();
            _weaponAspect.Init(_world);

            _healthAspect = new HealthAspect();
            _healthAspect.Init(_world);

            _asteroidAspect = new AsteroidAspect();
            _asteroidAspect.Init(_world);
        }

        public void PostInit()
        {
            _entityAspect.PostInit();
            _transformAspect.PostInit();
            _prefabAspect.PostInit();
            _prefabReferenceAspect.PostInit();
            _playerAspect.PostInit();
            _collisionAspect.PostInit();
            _physicsBodyAspect.PostInit();
            _portalAspect.PostInit();
            _weaponAspect.PostInit();
            _healthAspect.PostInit();
            _asteroidAspect.PostInit();
        }

        public ProtoWorld World()
        {
            return _world;
        }
    }
}
