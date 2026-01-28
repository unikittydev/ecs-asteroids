using System.Linq;
using Asteroids.Transform.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Asteroids.Conversion.Unity
{
    /// <summary>
    /// Система конвертации объектов в сущности.
    /// </summary>
    public class ConversionSystem : SystemBase
    {
        protected override void Init(IProtoSystems systems)
        {
            GameObject[] gameObjectsToConvert = SceneManager.GetActiveScene().GetRootGameObjects();
            GameObjectConverter[] goConverters = gameObjectsToConvert
                .SelectMany(go => go.GetComponentsInChildren<GameObjectConverter>())
                .ToArray();

            ConversionService conversionService = systems.GetService<ConversionService>();
            conversionService.ConvertGameObjectsToEntities(World, goConverters);
        }
    }
}