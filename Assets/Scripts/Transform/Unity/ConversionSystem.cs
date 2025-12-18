using Asteroids.Transform.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Asteroids.Conversion.Unity
{
    public class ConversionSystem : SystemBase
    {
        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            GameObject[] gameObjectsToConvert = SceneManager.GetActiveScene().GetRootGameObjects();

            ConversionService conversion = systems.GetService<ConversionService>();
            conversion.ConvertGameObjectsToEntities(gameObjectsToConvert, world);
        }
    }
}