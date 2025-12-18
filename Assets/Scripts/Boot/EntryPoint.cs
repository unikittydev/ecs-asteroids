using Asteroids.Conversion.Unity;
using Asteroids.Input;
using Asteroids.Input.Unity;
using Asteroids.Logger.Unity;
using Asteroids.Physics;
using Asteroids.Player;
using Asteroids.Portal;
using Asteroids.Prefabs.Unity;
using Asteroids.Profiler.Unity;
using Asteroids.Time;
using Asteroids.Time.Unity;
using Asteroids.Transform.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Boot
{
    public class EntryPoint : MonoBehaviour
    {
        private ProtoWorld _world;
        private IProtoSystems _initializationSystems;
        private IProtoSystems _updateLoopSystems;
        private IProtoSystems _fixedUpdateLoopSystems;
        private IProtoSystems _lateUpdateLoopSystems;

        private ITimeService _time;
        private IInputService _input;
        private ILoggerService _logger;
        private IProfilerService _profiler;
        private ConversionService _conversion;

        private void Awake()
        {
            InitializeWorld();
            InitializeServices();
            InitializeInitializationGroup();
            InitializeUpdateGroup();
            InitializeLateUpdateGroup();
            InitializeFixedUpdateGroup();
        }

        private void Start()
        {
            _initializationSystems?.Run();
        }

        private void Update()
        {
            _updateLoopSystems?.Run();
        }

        private void LateUpdate()
        {
            _lateUpdateLoopSystems?.Run();
        }

        private void FixedUpdate()
        {
            _fixedUpdateLoopSystems?.Run();
        }

        private void OnDestroy()
        {
            CleanupSystems();
            _world?.Destroy();
            _world = null;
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
        }

        private void InitializeInitializationGroup()
        {
            _initializationSystems = new ProtoSystems(_world);
            _initializationSystems
                .AddSystem(new PlayerInputMoveSystem())
                .AddSystem(new ConversionSystem())
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<IInputService>(_input)
                .AddServiceAs<ILoggerService>(_logger)
                .AddServiceAs<ConversionService>(_conversion)
                .Init();
        }

        private void InitializeUpdateGroup()
        {
            _updateLoopSystems = new ProtoSystems(_world);
            _updateLoopSystems
                .AddSystem(new PortalSystem())
                .AddSystem(new TransformSystem())
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .Init();
        }

        private void InitializeLateUpdateGroup()
        {
            _lateUpdateLoopSystems = new ProtoSystems(_world);
            _lateUpdateLoopSystems
                .AddSystem(new PrefabInstantiationSystem())
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .AddServiceAs<ConversionService>(_conversion)
                .Init();
        }

        private void InitializeFixedUpdateGroup()
        {
            _fixedUpdateLoopSystems = new ProtoSystems(_world);
            _fixedUpdateLoopSystems
                .AddSystem(new PlayerMovementSystem())
                .AddSystem(new PhysicsMovementSystem())
                .AddSystem(new PhysicsCollisionSystem())
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .Init();
        }

        private void CleanupSystems()
        {
            _initializationSystems?.Destroy();
            _initializationSystems = null;
            _updateLoopSystems?.Destroy();
            _updateLoopSystems = null;
            _lateUpdateLoopSystems?.Destroy();
            _lateUpdateLoopSystems = null;
            _fixedUpdateLoopSystems?.Destroy();
            _fixedUpdateLoopSystems = null;
        }
    }
}
