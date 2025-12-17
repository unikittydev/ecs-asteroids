using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsProto;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Asteroids.Conversion.Unity
{
    public class ConversionSystem : SystemBase
    {
        protected override void Init(IProtoSystems systems)
        {
            GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();

            IEnumerable<GameObjectConverter> goConverters = rootGameObjects.SelectMany(go => go.GetComponentsInChildren<GameObjectConverter>());

            List<Converter> converters = new();

            ProtoWorld world = systems.World();

            foreach (GameObjectConverter goConverter in goConverters)
            {
                ProtoEntity e = world.NewEntity();

                converters.Clear();
                goConverter.GetComponents(converters);

                foreach (Converter converter in converters)
                {
                    converter.ConvertInternal(world, e);
                }

                goConverter.ConvertInternal(world, e);
            }
        }
    }
}