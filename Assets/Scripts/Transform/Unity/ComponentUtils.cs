using JetBrains.Annotations;
using UnityEngine;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Утилиты для монобехов.
    /// </summary>
    public static class ComponentUtils
    {
        [NotNull]
        public static T GetOrAdd<T>(this Component component) where T : Component
        {
            return GetOrAdd<T>(component.gameObject);
        }

        [NotNull]
        public static T GetOrAdd<T>(this GameObject go) where T : Component
        {
            if (go.TryGetComponent(out T result))
            {
                return result;
            }

            return go.AddComponent<T>();
        }
    }
}