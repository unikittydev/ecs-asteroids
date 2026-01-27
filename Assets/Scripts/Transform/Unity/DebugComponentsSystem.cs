using System;
using System.Collections.Generic;
using System.Reflection;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Asteroids.Transform.Unity
{
    public class DebugComponentsSystem : SystemBase, IProtoEventListener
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
                ref DebugTransformReference debugTrReference = ref _transformAspect.DebugTransforms.Get(e);

                if (_transformAspect.Transforms.Has(e))
                {
                    ref TransformReference trReference = ref _transformAspect.Transforms.Get(e);

                    if (debugTrReference.Transform != trReference.Transform)
                    {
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

        public void OnEntityCreated(ProtoEntity e)
        {
            UnityEngine.Transform tr = new GameObject($"e:{e.ToString()}").transform;

            ref DebugTransformReference trReference = ref _transformAspect.DebugTransforms.Add(e);
            trReference.Transform = tr;
        }

        public void OnEntityChanged(ProtoEntity entity, ushort poolId, bool added)
        {

        }

        public void OnEntityDestroyed(ProtoEntity entity)
        {

        }

        public void OnWorldResized(int capacity)
        {

        }

        public void OnWorldDestroyed()
        {

        }
    }
}