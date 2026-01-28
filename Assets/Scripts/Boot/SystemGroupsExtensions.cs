using Asteroids.Aliens;
using Asteroids.Conversion.Unity;
using Asteroids.Objects;
using Asteroids.Objects.Asteroids;
using Asteroids.Objects.HealthSystem;
using Asteroids.Objects.Spawners;
using Asteroids.Physics;
using Asteroids.Player;
using Asteroids.Player.Unity;
using Asteroids.PlayerUI.Unity;
using Asteroids.Portal;
using Asteroids.Prefabs.Unity;
using Asteroids.Transform.Unity;
using Asteroids.Weapons;
using Leopotam.EcsProto;

namespace Asteroids.Boot
{
    public static class SystemGroupsExtensions
    {
        public static IProtoSystems AddPlayerInputGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new PlayerInputMoveSystem());
        }

        public static IProtoSystems AddConversionGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new ConversionSystem());
        }

        public static IProtoSystems AddPortalGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new PortalSystem());
        }

        public static IProtoSystems AddPlayerGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new PlayerBulletFiringSystem())
                .AddSystem(new PlayerLaserFiringSystem())
                .AddSystem(new PlayerScoreSystem())
                .AddSystem(new PlayerDamageOnCollisionSystem());
        }

        public static IProtoSystems AddLaserLifetimeGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new LaserLifetimeSystem());
        }

        public static IProtoSystems AddHealthSystemGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new InvincibilitySystem())
                .AddSystem(new DamageSystem())
                .AddSystem(new DeathSystem());
        }

        public static IProtoSystems AddObjectsGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new RandomSpawnerSystem())
                .AddSystem(new AsteroidDestructionSystem());
        }

        public static IProtoSystems AddTransformGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new TransformSystem());
        }

        public static IProtoSystems AddPlayerHUDGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new PlayerPositionHUDSystem())
                .AddSystem(new PlayerSpeedHUDSystem())
                .AddSystem(new PlayerHealthHUDSystem())
                .AddSystem(new PlayerLaserHUDSystem())
                .AddSystem(new PlayerLoseScreenHUDSystem());
        }

        public static IProtoSystems AddEntityLifetimeGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new PrefabInstantiationSystem())
                .AddSystem(new EntityDestructionSystem());
        }

        public static IProtoSystems AddEntityDebugGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new DebugComponentsSystem());
        }

        public static IProtoSystems AddMovementFixedGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new PlayerMovementSystem())
                .AddSystem(new AlienAvoidanceSystem())
                .AddSystem(new AlienMovementSystem());
        }

        public static IProtoSystems AddWeaponsFixedGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new BulletMoveSystem())
                .AddSystem(new BulletCollisionSystem())
                .AddSystem(new LaserDamageSystem());
        }

        public static IProtoSystems AddPhysicsFixedGroup(this IProtoSystems systems)
        {
            return systems
                .AddSystem(new PhysicsMovementSystem())
                .AddSystem(new PhysicsCollisionSystem())
                .AddSystem(new CollisionEventsSystem());
        }
    }
}