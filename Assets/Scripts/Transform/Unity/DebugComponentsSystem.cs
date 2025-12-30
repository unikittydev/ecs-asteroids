using System;
using System.Collections.Generic;
using System.Reflection;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Transform.Unity
{
    public class DebugComponentsSystem : SystemBase
    {
        private readonly Dictionary<Type, FieldInfo[]> _typeToFieldMap = new();

        private ProtoWorld _world;
        private Slice<IProtoPool> _pools;

        private TransformWithReferenceAspect _transformAspect;

        private IProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            _world = systems.World();
            _pools = _world.Pools();

            _transformAspect = _world.Aspect<TransformWithReferenceAspect>();

            _it = _world
                .Iterator()
                .Include<TransformReference>()
                .Create();
        }

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                UnityEngine.Transform tr = _transformAspect.Transforms.Get(e).Transform;
                ProtoEntityDebugInfo debugInfo = tr.GetOrAdd<ProtoEntityDebugInfo>();
                debugInfo.Components.Clear();

                foreach (IProtoPool pool in _pools)
                {
                    if (!pool.Has(e))
                    {
                        continue;
                    }
                    object component = pool.Raw(e);
                    object[] fieldValues = GetFieldsValues(component, out FieldInfo[] fields);

                    DebugComponentData data = new(component.GetType().Name);

                    for (int i = 0; i < fieldValues.Length; i++)
                    {
                        object fieldValue = fieldValues[i];
                        string fieldName = fields[i].Name;
                        data.AddField(fieldValue, fieldName);
                    }

                    debugInfo.Components.Add(data);
                }

                debugInfo.EntityId = e.GetHashCode();
            }
        }

        private object[] GetFieldsValues(object component, out FieldInfo[] fields)
        {
            if (!_typeToFieldMap.TryGetValue(component.GetType(), out fields))
            {
                fields = component.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
                _typeToFieldMap.Add(component.GetType(), fields);
            }

            object[] values = new object[fields.Length];
            for (int i = 0; i < fields.Length; i++)
            {
                values[i] = fields[i].GetValue(component);
            }

            return values;
        }
    }
}