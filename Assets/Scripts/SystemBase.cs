using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids
{
    public class SystemBase : IProtoInitSystem, IProtoRunSystem, IProtoDestroySystem
    {
        private IProfilerService _profiler;

        void IProtoInitSystem.Init(IProtoSystems systems)
        {
            string name = $"{GetType().Name}/Init()";
            _profiler = systems.GetService<IProfilerService>();
            _profiler.BeginSample(name);
            Init(systems);
            _profiler.EndSample(name);
        }

        void IProtoRunSystem.Run()
        {
            string name = $"{GetType().Name}/Run()";
            _profiler.BeginSample(name);
            Run();
            _profiler.EndSample(name);
        }

        void IProtoDestroySystem.Destroy()
        {
            string name = $"{GetType().Name}/Destroy()";
            _profiler.BeginSample(name);
            Destroy();
            _profiler.EndSample(name);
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
