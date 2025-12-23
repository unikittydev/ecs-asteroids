using System.Collections.Generic;
using Asteroids.Conversion.Unity;
using Asteroids.Prefabs.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Asteroids.Transform.Unity
{
    public class ConversionService
    {
        private readonly Dictionary<GameObject, ProtoEntity> _convertedObjects = new();
        private readonly List<GameObjectConverter> _goConverters = new();
        private readonly List<Converter> _converters = new();

        public void ConvertGameObjectsToEntities(in ProtoWorld world, params GameObject[] gameObjects)
        {
            foreach (GameObject go in gameObjects)
            {
                ConvertGameObjectToEntity(world, go);
            }
        }

        public ProtoEntity ConvertGameObjectToEntity(in ProtoWorld world, GameObject go)
        {
            if (_convertedObjects.TryGetValue(go, out ProtoEntity e))
            {
                return e;
            }

            e = world.NewEntity();
            go.GetComponentsInChildren(_goConverters);

            for (int i = 0; i < _goConverters.Count; i++)
            {
                GameObjectConverter goConverter = _goConverters[i];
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
            }

            _goConverters.Clear();
            _convertedObjects.Add(go, e);

            return e;
        }

        private ProtoEntity GetOrCreatePrefab(ProtoWorld world, GameObject go)
        {
            if (_convertedObjects.TryGetValue(go, out ProtoEntity e))
            {
                return e;
            }

            e = ConvertGameObjectToEntity(world, go);
            AddPrefabLink(world, e, go);
            return e;
        }

        private void AddPrefabLink(in ProtoWorld world, in ProtoEntity e, GameObject prefab)
        {
            world.AddComponents(e, (ref PrefabReference link) =>
            {
                link.Prefab = prefab;
            });
        }
    }
}
