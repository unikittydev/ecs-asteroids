using System.Collections.Generic;
using Asteroids.Conversion.Unity;
using Asteroids.Prefabs.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Сервис конвертации GameObject в сущность.
    /// Может конвертировать только объекты на сцене.
    /// GameObject при конвертации остаётся, но его конвертеры уничтожаются.
    /// </summary>
    public class ConversionService
    {
        private readonly Dictionary<GameObject, ProtoEntity> _convertedObjects = new();
        private readonly Dictionary<GameObject, ProtoEntity> _prefabs = new();
        private readonly List<Converter> _converters = new();

        public void ConvertGameObjectsToEntities(in ProtoWorld world, params GameObjectConverter[] gameObjects)
        {
            foreach (GameObjectConverter goConverter in gameObjects)
            {
                ConvertGameObjectToEntity(world, goConverter);
            }
        }

        public ProtoEntity ConvertGameObjectToEntity(in ProtoWorld world, GameObjectConverter goConverter)
        {
            if (_convertedObjects.TryGetValue(goConverter.gameObject, out ProtoEntity e))
            {
                return e;
            }

            e = world.NewEntity();

            goConverter.GetComponents(_converters);

            for (int j = 0; j < _converters.Count; j++)
            {
                Converter converter = _converters[j];
                converter.ConvertInternal(world, e, GetOrCreatePrefab);
            }

            for (int j = 0; j < _converters.Count; j++)
            {
                Converter converter = _converters[j];
                Object.Destroy(converter);
            }

            _converters.Clear();
            _convertedObjects.Add(goConverter.gameObject, e);

            Object.Destroy(goConverter);

            return e;
        }

        /// <summary>
        /// Получает или создаёт новый префаб. Можно передать как объект со сцены, так и внешний.
        /// </summary>
        private ProtoEntity GetOrCreatePrefab(ProtoWorld world, GameObject go)
        {
            if (_prefabs.TryGetValue(go, out ProtoEntity e))
            {
                return e;
            }

            e = world.NewEntityWithComponents((ref PrefabReference link) =>
            {
                link.Prefab = go;
            });
            _prefabs.Add(go, e);

            return e;
        }
    }
}
