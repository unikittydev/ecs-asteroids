using System.Linq;
using Asteroids.Input;
using Asteroids.Input.Unity;
using Asteroids.Logger.Unity;
using Asteroids.Profiler.Unity;
using Asteroids.Time;
using Asteroids.Time.Unity;
using Asteroids.Transform.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Asteroids.Boot
{
    /// <summary>
    /// Раннер всех игровых систем.
    /// </summary>
    public class SystemsRunner
    {
        private struct EntityUpdate { }
        private struct EntityFixedUpdate { }

        private readonly ProtoWorld _world;

        private IProtoSystems _initializationSystems;
        private IProtoSystems _updateLoopSystems;
        private IProtoSystems _fixedUpdateLoopSystems;

        private readonly ITimeService _time;
        private readonly IInputService _input;
        private readonly ILoggerService _logger;
        private readonly IProfilerService _profiler;
        private readonly ConversionService _conversion;
        private readonly IRandomService _random;

        private SystemsRunner()
        {
            _time = new TimeService();
            _input = new InputService();
            _logger = new UnityLogger();
            _profiler = new UnityProfiler();
            _conversion = new ConversionService();
            _random = new RandomService();
        }

        public SystemsRunner(ProtoWorld world) : this()
        {
            _world = world;

            _initializationSystems = new ProtoSystems(_world);
            _updateLoopSystems = new ProtoSystems(_world);

            ResetDefaultLoop();
        }

        public void InitInitializationGroup()
        {
            _initializationSystems
                .AddPlayerInputGroup()
                .AddConversionGroup()
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .AddServiceAs<IInputService>(_input)
                .AddServiceAs<ConversionService>(_conversion)
                .Init();
        }

        public void InitUpdateGroup()
        {
            _updateLoopSystems
                .AddPortalGroup()
                .AddPlayerGroup()
                .AddLaserLifetimeGroup()
                .AddHealthSystemGroup()
                .AddObjectsGroup()
                .AddTransformGroup()
                .AddPlayerHUDGroup()
                .AddEntityLifetimeGroup()
                .AddEntityDebugGroup()
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .AddServiceAs<IRandomService>(_random)
                .AddServiceAs<ConversionService>(_conversion)
                .Init();

            AddSystemWithCallback<Update.ScriptRunBehaviourUpdate, EntityUpdate>(_updateLoopSystems.Run);
        }

        public void InitFixedUpdateGroup()
        {
            _fixedUpdateLoopSystems = new ProtoSystems(_world);
            _fixedUpdateLoopSystems
                .AddMovementFixedGroup()
                .AddWeaponsFixedGroup()
                .AddPhysicsFixedGroup()
                .AddServiceAs<IProfilerService>(_profiler)
                .AddServiceAs<ITimeService>(_time)
                .AddServiceAs<ILoggerService>(_logger)
                .Init();

            AddSystemWithCallback<FixedUpdate.ScriptRunBehaviourFixedUpdate, EntityFixedUpdate>(_fixedUpdateLoopSystems.Run);
        }

        public void RunInitializationSystems()
        {
            _initializationSystems?.Run();
        }

        public void Destroy()
        {
            _initializationSystems?.Destroy();
            _initializationSystems = null;
            _updateLoopSystems?.Destroy();
            _updateLoopSystems = null;
            _fixedUpdateLoopSystems?.Destroy();
            _fixedUpdateLoopSystems = null;
        }

        private void ResetDefaultLoop()
        {
            PlayerLoopSystem loop = PlayerLoop.GetDefaultPlayerLoop();
            PlayerLoop.SetPlayerLoop(loop);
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