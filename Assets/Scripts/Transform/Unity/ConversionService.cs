using System;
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
        public void ConvertGameObjectsToEntities(GameObject[] gameObjects, in ProtoWorld world)
        {
            Dictionary<GameObject, ProtoEntity> convertedObjects = new();
            List<PrefabData> prefabs = new();

            foreach (GameObject go in gameObjects)
            {
                ProtoEntity e = ConvertSceneGameObjectToEntityInternal(go, world, prefabs);
                convertedObjects.Add(go, e);
            }

            foreach (PrefabData prefabData in prefabs)
            {
                bool hasValue = convertedObjects.TryGetValue(prefabData.Prefab, out ProtoEntity prefab);
                TryCreatePrefab(world, prefab, prefabData, () => hasValue);
            }
        }

        public ProtoEntity ConvertGameObjectToEntity(GameObject go, in ProtoWorld world)
        {
            List<PrefabData> prefabs = new();

            ProtoEntity e = ConvertSceneGameObjectToEntityInternal(go, world, prefabs);

            foreach (PrefabData prefabData in prefabs)
            {
                TryCreatePrefab(world, e, prefabData, () => go == prefabData.Prefab);
            }

            return e;
        }

        private void TryCreatePrefab(in ProtoWorld world, in ProtoEntity entity, PrefabData prefabData, in Func<bool> entityWasConverted)
        {
            if (entityWasConverted())
            {
                prefabData.OnPrefabConverted?.Invoke(entity);
            }
            else
            {
                world.NewEntityWithComponents((ProtoEntity e, ref PrefabReference link) =>
                {
                    link.Prefab = prefabData.Prefab;
                    prefabData.OnPrefabConverted?.Invoke(e);
                });
            }
        }

        private ProtoEntity ConvertSceneGameObjectToEntityInternal(GameObject go, in ProtoWorld world, List<PrefabData> prefabs)
        {
            ProtoEntity e = world.NewEntity();

            GameObjectConverter[] goConverters = go.GetComponentsInChildren<GameObjectConverter>();

            ConvertGameObject(goConverters, e, world, prefabs);
            DestroyConverters(goConverters);

            return e;
        }

        private void ConvertGameObject(GameObjectConverter[] goConverters, in ProtoEntity e, in ProtoWorld world, List<PrefabData> prefabs)
        {
            foreach (GameObjectConverter goConverter in goConverters)
            {
                Converter[] converters = goConverter.GetComponents<Converter>();

                foreach (Converter converter in converters)
                {
                    converter.ConvertInternal(world, e, prefabs);
                }
                goConverter.ConvertInternal(world, e);
            }
        }

        private static void DestroyConverters(GameObjectConverter[] goConverters)
        {
            foreach (GameObjectConverter goConverter in goConverters)
            {
                Converter[] converters = goConverter.GetComponents<Converter>();

                foreach (Converter converter in converters)
                {
                    Object.Destroy(converter);
                }
                Object.Destroy(goConverter);
            }
        }
    }
}
