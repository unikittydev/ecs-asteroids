using System;
using System.Collections.Generic;
using Leopotam.EcsProto;
using UnityEngine;
using Object = UnityEngine.Object;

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

    [Serializable]
    public class DebugFieldData
    {
        public string FieldName;
        public DebugFieldType Type;

        // Serialized values
        public int IntValue;
        public float FloatValue;
        public string StringValue;
        public bool BoolValue;
        public int EntityIdValue;
        public Object ObjectValue;
        public Vector2 PositionValue;

        public object GetValue()
        {
            return Type switch
            {
                DebugFieldType.Int => IntValue,
                DebugFieldType.Float => FloatValue,
                DebugFieldType.String => StringValue,
                DebugFieldType.Bool => BoolValue,
                DebugFieldType.Entity => EntityIdValue,
                DebugFieldType.UnityObject => ObjectValue,
                DebugFieldType.Position => PositionValue,
                _ => null
            };
        }

        public void SetValue(object value, string fieldName)
        {
            FieldName = FormatComponentName(fieldName);

            switch (value)
            {
                case int intVal:
                    Type = DebugFieldType.Int;
                    IntValue = intVal;
                    break;
                case float floatVal:
                    Type = DebugFieldType.Float;
                    FloatValue = floatVal;
                    break;
                case string strVal:
                    Type = DebugFieldType.String;
                    StringValue = strVal;
                    break;
                case bool boolVal:
                    Type = DebugFieldType.Bool;
                    BoolValue = boolVal;
                    break;
                case ProtoEntity e:
                    Type = DebugFieldType.Entity;
                    EntityIdValue = e.GetHashCode();
                    break;
                case Object obj:
                    Type = DebugFieldType.UnityObject;
                    ObjectValue = obj;
                    break;
                case Utils.Vector2 vec:
                    Type = DebugFieldType.Position;
                    PositionValue = new Vector2(vec.X, vec.Y);
                    break;
            }
        }

        private string FormatComponentName(string typeName)
        {
            // Use Unity's ObjectNames.NicifyVariableName for proper formatting
#if UNITY_EDITOR
            return UnityEditor.ObjectNames.NicifyVariableName(typeName);
#else
            return string.Empty;
#endif
        }
    }
}