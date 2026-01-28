using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Objects.Spawners.Unity
{
    /// <summary>
    /// Конвертер спавнера, который назначает объектам случайные скорости при создании.
    /// </summary>
    public class RandomSpawnerVelocitiesConverter : Converter
    {
        [Header("Random Settings")]
        [SerializeField] private float _minSpawnVelocity;
        [SerializeField] private float _maxSpawnVelocity;
        [SerializeField] private float _minSpawnTorque;
        [SerializeField] private float _maxSpawnTorque;

        [Header("Initial Settings")]
        [SerializeField] private float _initialSpawnVelocity;
        [SerializeField] private float _initialSpawnTorque;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref SpawnerVelocitiesData velocitiesData, ref NextSpawnVelocitiesData nextSpawnVelocitiesData) =>
            {
                velocitiesData.MinSpawnVelocity = _minSpawnVelocity;
                velocitiesData.MaxSpawnVelocity = _maxSpawnVelocity;
                velocitiesData.MinSpawnTorque = _minSpawnTorque;
                velocitiesData.MaxSpawnTorque = _maxSpawnTorque;

                nextSpawnVelocitiesData.SpawnVelocity = _initialSpawnVelocity;
                nextSpawnVelocitiesData.SpawnTorque = _initialSpawnTorque;
            });
        }
    }
}