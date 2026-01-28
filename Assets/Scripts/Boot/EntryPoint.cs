using System.Linq;
using Asteroids.Aliens;
using Asteroids.Conversion.Unity;
using Asteroids.Input;
using Asteroids.Input.Unity;
using Asteroids.Logger.Unity;
using Asteroids.Objects;
using Asteroids.Physics;
using Asteroids.Player;
using Asteroids.Player.Unity;
using Asteroids.Portal;
using Asteroids.Prefabs.Unity;
using Asteroids.Profiler.Unity;
using Asteroids.Time;
using Asteroids.Time.Unity;
using Asteroids.Transform.Unity;
using Asteroids.Utils;
using Asteroids.Weapons;
using Leopotam.EcsProto;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Asteroids.Boot
{
    public struct EntityEarlyUpdate { }
    public struct EntityUpdate { }
    public struct EntityFixedUpdate { }
    public struct EntityLateUpdate { }
    public struct EntityPostLateUpdate { }

    /// <summary>
    /// Точка входа в игру.
    /// </summary>
    public class EntryPoint : MonoBehaviour
    {
        private ProtoWorld _world;
        private IProtoSystems _initializationSystems;
        private IProtoSystems _earlyUpdateLoopSystems;
        private IProtoSystems _updateLoopSystems;
        private IProtoSystems _fixedUpdateLoopSystems;
        private IProtoSystems _lateUpdateLoopSystems;
        private IProtoSystems _postLateUpdateLoopSystems;

        private ITimeService _time;
        private IInputService _input;
        private ILoggerService _logger;
        private IProfilerService _profiler;
        private ConversionService _conversion;
        private IRandomService _random;

        private DebugProtoEventListener _debugEventListener;

        [SerializeField] private bool _logEntityEvents;

        private void Awake()
        {
            PlayerLoopSystem loop = PlayerLoop.GetDefaultPlayerLoop();
            PlayerLoop.SetPlayerLoop(loop);

            InitializeWorld();
            InitializeServices();
            InitializeEventListeners();
            InitializeInitializationGroup();
            InitializeEarlyUpdateGroup();
            InitializeFixedUpdateGroup();
            InitializeUpdateGroup();
            InitializeLateUpdateGroup();
            InitializePostLateUpdateGroup();
        }

        private void InitializeEventListeners()
        {
            _debugEventListener = new DebugProtoEventListener(_world);
            _world.AddEventListener(_debugEventListener);

            _debugEventListener.LogEntityEvents = _logEntityEvents;
        }

        private void Start()
        {
            _initializationSystems.Run();
        }

        private void OnDestroy()
        {
            CleanupSystems();
            _world?.Destroy();
            _world = null;
        }

        private void OnValidate()
        {
            if (_debugEventListener != null)
            {
                _debugEventListener.LogEntityEvents = _logEntityEvents;
            }
        }

        private void InitializeWorld()
        {
            _world = new ProtoWorld(new RootAspect());
        }

        private void InitializeServices()
        {
            _time = new TimeService();
            _input = new InputService();
            _logger = new UnityLogger();
            _profiler = new UnityProfiler();
            _conversion = new ConversionService();
            _random = new RandomService();
        }

        private void InitializeInitializationGroup()
        {
            _initializationSystems = new ProtoSystems(_world);
            _initializationSystems
                .AddSystem(new PlayerInputMoveSystem())
                .AddSystem(new ConversionSystem())
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .AddServiceAs<IInputService>(_input)
                .AddServiceAs<ConversionService>(_conversion)
                .Init();
        }

        private void InitializeEarlyUpdateGroup()
        {
            _earlyUpdateLoopSystems = new ProtoSystems(_world);
            _earlyUpdateLoopSystems
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .AddServiceAs<ConversionService>(_conversion)
                .Init();

            AddSystemWithCallback<EarlyUpdate, EntityEarlyUpdate>(_earlyUpdateLoopSystems.Run);
        }

        private void InitializePostLateUpdateGroup()
        {
            _postLateUpdateLoopSystems = new ProtoSystems(_world);
            _postLateUpdateLoopSystems
                .AddSystem(new PrefabInstantiationSystem())
                .AddSystem(new EntityDestructionSystem())
                .AddSystem(new DebugComponentsSystem())
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .AddServiceAs<ConversionService>(_conversion)
                .Init();

            AddSystemWithCallback<PostLateUpdate, EntityPostLateUpdate>(_postLateUpdateLoopSystems.Run);
        }

        private void InitializeUpdateGroup()
        {
            _updateLoopSystems = new ProtoSystems(_world);
            _updateLoopSystems
                .AddSystem(new PortalSystem())
                .AddSystem(new PlayerBulletFiringSystem())
                .AddSystem(new PlayerLaserFiringSystem())
                .AddSystem(new PlayerScoreSystem())
                .AddSystem(new PlayerDamageOnCollisionSystem())
                .AddSystem(new LaserLifetimeSystem())
                .AddSystem(new InvincibilitySystem())
                .AddSystem(new DamageSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new RandomSpawnerSystem())
                .AddSystem(new AsteroidDestructionSystem())
                .AddSystem(new TransformSystem())
                .AddSystem(new PlayerPositionHUDSystem())
                .AddSystem(new PlayerSpeedHUDSystem())
                .AddSystem(new PlayerHealthHUDSystem())
                .AddSystem(new PlayerLaserHUDSystem())
                .AddSystem(new PlayerLoseScreenHUDSystem())
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .AddServiceAs<IRandomService>(_random)
                .Init();

            AddSystemWithCallback<Update.ScriptRunBehaviourUpdate, EntityUpdate>(_updateLoopSystems.Run);
        }

        private void InitializeLateUpdateGroup()
        {
            _lateUpdateLoopSystems = new ProtoSystems(_world);
            _lateUpdateLoopSystems
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .Init();

            AddSystemWithCallback<PreLateUpdate.ScriptRunBehaviourLateUpdate, EntityLateUpdate>(_lateUpdateLoopSystems.Run);
        }

        private void InitializeFixedUpdateGroup()
        {
            _fixedUpdateLoopSystems = new ProtoSystems(_world);
            _fixedUpdateLoopSystems
                .AddSystem(new PlayerMovementSystem())
                .AddSystem(new AlienAvoidanceSystem())
                .AddSystem(new AlienMovementSystem())
                .AddSystem(new BulletMoveSystem())
                .AddSystem(new BulletCollisionSystem())
                .AddSystem(new LaserDamageSystem())
                .AddSystem(new PhysicsMovementSystem())
                .AddSystem(new PhysicsCollisionSystem())
                .AddSystem(new CollisionEventsSystem())
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .Init();

            AddSystemWithCallback<FixedUpdate.ScriptRunBehaviourFixedUpdate, EntityFixedUpdate>(_fixedUpdateLoopSystems.Run);
        }

        private void CleanupSystems()
        {
            _initializationSystems?.Destroy();
            _initializationSystems = null;
            _earlyUpdateLoopSystems?.Destroy();
            _earlyUpdateLoopSystems = null;
            _updateLoopSystems?.Destroy();
            _updateLoopSystems = null;
            _lateUpdateLoopSystems?.Destroy();
            _lateUpdateLoopSystems = null;
            _fixedUpdateLoopSystems?.Destroy();
            _fixedUpdateLoopSystems = null;
            _postLateUpdateLoopSystems?.Destroy();
            _postLateUpdateLoopSystems = null;
        }

        private static void AddSystemWithCallback<T, TAdd>(PlayerLoopSystem.UpdateFunction callback)
        {
            PlayerLoopSystem newSystem = new()
            {
                updateDelegate = callback,
                type = typeof(TAdd)
            };

            PlayerLoopSystem defaultSystems = PlayerLoop.GetCurrentPlayerLoop();
            AddSystem<T>(ref defaultSystems, newSystem);
            PlayerLoop.SetPlayerLoop(defaultSystems);
        }

        private static bool AddSystem<T>(ref PlayerLoopSystem system, PlayerLoopSystem replacement)
        {
            if (system.type == typeof(T))
            {
                system.subSystemList = system.subSystemList != null
                    ? system.subSystemList.Concat(new[] { replacement }).ToArray()
                    : new[] { replacement };
                return true;
            }
            if (system.subSystemList != null)
            {
                for (var i = 0; i < system.subSystemList.Length; i++)
                {
                    if (AddSystem<T>(ref system.subSystemList[i], replacement))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
