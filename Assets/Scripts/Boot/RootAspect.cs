using Asteroids.Aliens;
using Asteroids.Objects;
using Asteroids.Objects.Asteroids;
using Asteroids.Objects.HealthSystem;
using Asteroids.Objects.Spawners;
using Asteroids.Physics;
using Asteroids.Player;
using Asteroids.Player.Unity;
using Asteroids.PlayerUI.Unity;
using Asteroids.Portal;
using Asteroids.Prefabs;
using Asteroids.Prefabs.Unity;
using Asteroids.Transform.Unity;
using Asteroids.Weapons;

namespace Asteroids.Boot
{
    /// <summary>
    /// Корневой аспект мира.
    /// </summary>
    public class RootAspect : AspectBase
    {
        [CreateAspect] private EntityAspect _entityAspect;
        [CreateAspect] private TransformWithReferenceAspect _transformAspect;
        [CreateAspect] private PrefabAspect _prefabAspect;
        [CreateAspect] private PrefabReferenceAspect _prefabReferenceAspect;
        [CreateAspect] private PlayerAspect _playerAspect;
        [CreateAspect] private PhysicsAspect _physicsAspect;
        [CreateAspect] private CollisionAspect _collisionAspect;
        [CreateAspect] private PortalAspect _portalAspect;
        [CreateAspect] private WeaponAspect _weaponAspect;
        [CreateAspect] private HealthAspect _healthAspect;
        [CreateAspect] private AsteroidAspect _asteroidAspect;
        [CreateAspect] private UIAspect _uiAspect;
        [CreateAspect] private PlayerHUDAspect _playerHUDAspect;
        [CreateAspect] private AlienAspect _alienAspect;
        [CreateAspect] private SpawnerAspect _spawnerAspect;
        [CreateAspect] private ObstacleAspect m_obstacleAspect;
    }
}
