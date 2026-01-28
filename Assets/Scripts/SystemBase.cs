using Asteroids.Time;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids
{
    /// <summary>
    /// Базовая система. Автоматически инициализирует свои итераторы и аспекты.
    /// </summary>
    public abstract class SystemBase : IProtoInitSystem, IProtoRunSystem, IProtoDestroySystem
    {
        private ProtoWorld _world;

        private IProfilerService _profiler;
        private ITimeService _time;
        private ILoggerService _logger;

        protected ProtoWorld World => _world;
        protected IProfilerService Profiler => _profiler;
        protected ITimeService Time => _time;
        protected ILoggerService Logger => _logger;

        void IProtoInitSystem.Init(IProtoSystems systems)
        {
            #if ENABLE_PROFILER
            _profiler = systems.GetService<IProfilerService>();
            string name = $"{GetType().Name}.Init()";
            _profiler.BeginSample(name);
            #endif

            _world = systems.World();
            _time = systems.GetService<ITimeService>();
            _logger = systems.GetService<ILoggerService>();

            InitializerUtils.InitIterators(this, _world);
            InitializerUtils.GetChildAspects(this, _world);

            Init(systems);

            #if ENABLE_PROFILER
            _profiler.EndSample(name);
            #endif
        }

        void IProtoRunSystem.Run()
        {
            #if ENABLE_PROFILER
            string name = $"{GetType().Name}.Run()";
            _profiler.BeginSample(name);
            #endif
            Run();
            #if ENABLE_PROFILER
            _profiler.EndSample(name);
            #endif
        }

        void IProtoDestroySystem.Destroy()
        {
            #if ENABLE_PROFILER
            string name = $"{GetType().Name}.Destroy()";
            _profiler.BeginSample(name);
            #endif
            Destroy();
            #if ENABLE_PROFILER
            _profiler.EndSample(name);
            #endif
        }

        protected virtual void Init(IProtoSystems systems)
        {

        }

        protected virtual void Run()
        {

        }

        protected virtual void Destroy()
        {

        }
    }
}
