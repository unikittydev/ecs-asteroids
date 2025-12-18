using System;
using System.Collections.Generic;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Conversion.Unity
{
    [RequireComponent(typeof(GameObjectConverter))]
    public abstract class Converter : MonoBehaviour
    {
        private List<PrefabData> _prefabsData;

        internal void ConvertInternal(in ProtoWorld world, in ProtoEntity e, in List<PrefabData> prefabsData)
        {
            _prefabsData = prefabsData;
            Convert(world, e);
        }

        protected abstract void Convert(ProtoWorld world, ProtoEntity e);

        protected void AddPrefab(GameObject prefab, Action<ProtoEntity> onPrefabConverted = default)
        {
            _prefabsData.Add(new PrefabData
            {
                Prefab = prefab,
                OnPrefabConverted = onPrefabConverted,
            });
        }
    }
}