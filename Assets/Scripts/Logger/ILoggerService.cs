
using System.Diagnostics;

namespace Asteroids
{
    /// <summary>
    /// Сервис-логгер для систем, которые не знают о UnityEngine.
    /// </summary>
    public interface ILoggerService
    {
        [DebuggerStepThrough]
        void Log(object value);
        [DebuggerStepThrough]
        void Log(object value, object context);
        [DebuggerStepThrough]
        void Warning(object value);
        [DebuggerStepThrough]
        void Warning(object value, object context);
        [DebuggerStepThrough]
        void Error(object value);
        [DebuggerStepThrough]
        void Error(object value, object context);
    }
}
