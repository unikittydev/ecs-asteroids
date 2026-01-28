using System;
using System.Linq;
using System.Reflection;

namespace Asteroids.Utils
{
    internal static class ReflectionUtils
    {
        internal static FieldInfo[] GetFields<TField>(object @object)
        {
            return @object.GetType()
                .GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .Where(fi => (typeof(TField) == fi.FieldType || typeof(TField).IsAssignableFrom(fi.FieldType)))
                .ToArray();
        }

        internal static FieldInfo[] GetFieldsWithAttribute<TField, TAttribute>(object @object)
            where TAttribute : Attribute
        {
            return @object.GetType()
                .GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .Where(fi =>
                    fi.GetCustomAttributes<TAttribute>().Any()
                    && (typeof(TField) == fi.FieldType || typeof(TField).IsAssignableFrom(fi.FieldType)))
                .ToArray();
        }
    }
}