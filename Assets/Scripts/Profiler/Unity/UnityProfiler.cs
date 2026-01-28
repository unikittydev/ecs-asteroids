using System.Diagnostics;
using UnityEngine;

namespace Asteroids.Profiler.Unity
{
    /// <summary>
    /// <inheritdoc cref="IProfilerService"/>
    /// </summary>
    public class UnityProfiler : IProfilerService
    {
        [DebuggerStepThrough, HideInCallstack]
        public void BeginSample(string name)
        {
            UnityEngine.Profiling.Profiler.BeginSample(name);
        }

        [DebuggerStepThrough, HideInCallstack]
        public void EndSample(string name)
        {
            UnityEngine.Profiling.Profiler.EndSample();
        }
    }
}
