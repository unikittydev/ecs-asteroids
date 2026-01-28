using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Asteroids.Logger.Unity
{
    /// <summary>
    /// <inheritdoc cref="ILoggerService"/>
    /// </summary>
    public class UnityLogger : ILoggerService
    {
        [HideInCallstack]
        public void Log(object value)
        {
            Debug.Log(value);
        }

        [HideInCallstack]
        public void Log(object value, object context)
        {
            Debug.Log(value, context as Object);
        }

        [HideInCallstack]
        public void Warning(object value)
        {
            Debug.LogWarning(value);
        }

        [HideInCallstack]
        public void Warning(object value, object context)
        {
            Debug.LogWarning(value, context as Object);
        }

        [HideInCallstack]
        public void Error(object value)
        {
            Debug.LogError(value);
        }

        [HideInCallstack]
        public void Error(object value, object context)
        {
            Debug.LogError(value, context as Object);
        }
    }
}
