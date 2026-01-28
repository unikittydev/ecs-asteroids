using System;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Conversion.Unity
{
    /// <summary>
    /// Базовый конвертер.
    /// </summary>
    [RequireComponent(typeof(GameObjectConverter))]
    public abstract class Converter : MonoBehaviour
    {
        private Func<GameObject, ProtoEntity> _prefabFactory;

        internal void ConvertInternal(ProtoWorld world, in ProtoEntity e, Func<ProtoWorld, GameObject, ProtoEntity> prefabFactory)
        {
            _prefabFactory = go => prefabFactory.Invoke(world, go);
            Convert(world, e);
        }

        protected abstract void Convert(ProtoWorld world, ProtoEntity e);

        /// <summary>
        /// Возвращает сущность с ссылкой на префаб GameObject.
        /// </summary>
        protected ProtoEntity CreatePrefab(GameObject prefab)
        {
            return _prefabFactory.Invoke(prefab);
        }
    }
}