
using System.Diagnostics;

namespace Asteroids
{
    public interface ILoggerService
    {
        [DebuggerStepThrough]
        void Log(object value);
        [DebuggerStepThrough]
        void Log(object value, object context);
        [DebuggerStepThrough]
        void Warn(object value);
        [DebuggerStepThrough]
        void Warn(object value, object context);
        [DebuggerStepThrough]
        void Error(object value);
        [DebuggerStepThrough]
        void Error(object value, object context);
    }
}
