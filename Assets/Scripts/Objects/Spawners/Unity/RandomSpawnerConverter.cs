using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Objects.Spawners.Unity
{
    /// <summary>
    /// Конвертер спавнера случайных объектов.
    /// </summary>
    public class RandomSpawnerConverter : Converter
    {
        [SerializeField] private GameObject _asteroidPrefab;

        [Header("Random Settings")]
        [SerializeField] private int _minSpawnCount;
        [SerializeField] private int _maxSpawnCount;
        [SerializeField] private float _minSpawnTimeDuration;
        [SerializeField] private float _maxSpawnTimeDuration;
        [SerializeField] private float _minSpawnDistance;
        [SerializeField] private float _maxSpawnDistance;
        [SerializeField] private bool _randomizeRotation;

        [Header("Initial Settings")]
        [SerializeField] private int _initialSpawnCount;
        [SerializeField] private float _initialSpawnDistance;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref SpawnerWave spawner, ref NextSpawnData nextSpawn) =>
            {
                spawner.Prefab = CreatePrefab(_asteroidPrefab);
                spawner.MinSpawnCount = _minSpawnCount;
                spawner.MaxSpawnCount = _maxSpawnCount;
                spawner.MinSpawnTimeDuration = _minSpawnTimeDuration;
                spawner.MaxSpawnTimeDuration = _maxSpawnTimeDuration;
                spawner.MinSpawnDistance = _minSpawnDistance;
                spawner.MaxSpawnDistance = _maxSpawnDistance;
                spawner.RandomizeRotation = _randomizeRotation;

                nextSpawn.Prefab = spawner.Prefab;
                nextSpawn.SpawnCount = _initialSpawnCount;
                nextSpawn.SpawnTimeDuration = 0f;
                nextSpawn.SpawnDistance = _initialSpawnDistance;
                nextSpawn.RandomizeRotation = _randomizeRotation;

                nextSpawn.Counter = 0f;
            });
        }
    }
}