using System;
using System.Collections.Generic;
using UnityEngine;

namespace Asteroids.Transform.Unity
{
    [Serializable]
    public class DebugComponentData
    {
        public string ComponentName;
        [SerializeField] private List<DebugFieldData> _fields = new();

        public IReadOnlyList<DebugFieldData> Fields => _fields;

        public DebugComponentData(string componentName)
        {
            ComponentName = FormatComponentName(componentName);
        }

        public void AddField(object value, string fieldName)
        {
            DebugFieldData field = new();
            field.SetValue(value, fieldName);
            _fields.Add(field);
        }

        private string FormatComponentName(string typeName)
        {
#if UNITY_EDITOR
            return UnityEditor.ObjectNames.NicifyVariableName(typeName);
#else
            return string.Empty;
#endif
        }
    }
}