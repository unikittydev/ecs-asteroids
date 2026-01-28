using System;
using System.Collections.Generic;
using System.Reflection;
using Asteroids.Utils;
using Leopotam.EcsProto;
using Object = UnityEngine.Object;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Система отладки, отображающая компоненты всех текущих сущностей на сцене .
    /// </summary>
    public class DebugComponentsSystem : SystemBase
    {
        [GetAspect] private TransformWithReferenceAspect _transformAspect;

        private IProtoIt _it = ProtoIterator
            .Include<DebugTransformReference>()
            .Create();

        private readonly Dictionary<Type, FieldInfo[]> _typeToFieldMap = new();

        private Slice<IProtoPool> _pools;

        protected override void Init(IProtoSystems systems)
        {
            _pools = World.Pools();
        }

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                ref DebugTransformReference debugTrReference = ref _transformAspect.DebugTransformReference.Get(e);

                if (_transformAspect.TransformReference.Has(e))
                {
                    TransformReference trReference = _transformAspect.TransformReference.Get(e);

                    if (debugTrReference.Transform != trReference.Transform)
                    {
                        // Нужно удалить задублированную дебажную пустышку, которая была создана в OnEntityCreated, т.к. у сущности с TransformReference уже есть свой GameObject.
                        Object.Destroy(debugTrReference.Transform.gameObject);
                        debugTrReference.Transform = trReference.Transform;
                    }
                }

                UnityEngine.Transform tr = debugTrReference.Transform;
                ShowDebugInfoForEntity(e, tr);
            }
        }

        private void ShowDebugInfoForEntity(ProtoEntity e, UnityEngine.Transform tr)
        {
            ProtoEntityDebugInfo debugInfo = tr.GetOrAdd<ProtoEntityDebugInfo>();
            debugInfo.Components.Clear();
            debugInfo.EntityId = e.GetHashCode();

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