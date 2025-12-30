using Asteroids.Time;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids
{
    public abstract class SystemBase : IProtoInitSystem, IProtoRunSystem, IProtoDestroySystem
    {
        private IProfilerService _profiler;
        private ITimeService _time;
        private ILoggerService _logger;

        protected IProfilerService Profiler => _profiler;
        protected ITimeService Time => _time;
        protected ILoggerService Logger => _logger;

        void IProtoInitSystem.Init(IProtoSystems systems)
        {
            #if ENABLE_PROFILER
            string name = $"{GetType().Name}.Init()";
            _profiler = systems.GetService<IProfilerService>();
            _time = systems.GetService<ITimeService>();
            _logger = systems.GetService<ILoggerService>();
            _profiler.BeginSample(name);
            #endif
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
