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
    public class RootAspect : AspectBase
    {
        private ProtoWorld _world;

        [CreateAspect] private EntityAspect _entityAspect;
        [CreateAspect] private TransformWithReferenceAspect _transformAspect;
        [CreateAspect] private PrefabAspect _prefabAspect;
        [CreateAspect] private PrefabReferenceAspect _prefabReferenceAspect;
        [CreateAspect] private PlayerAspect _playerAspect;
        [CreateAspect] private PhysicsBodyAspect _physicsBodyAspect;
        [CreateAspect] private CollisionAspect _collisionAspect;
        [CreateAspect] private PortalAspect _portalAspect;
        [CreateAspect] private WeaponAspect _weaponAspect;
        [CreateAspect] private HealthAspect _healthAspect;
        [CreateAspect] private AsteroidAspect _asteroidAspect;
    }
}
