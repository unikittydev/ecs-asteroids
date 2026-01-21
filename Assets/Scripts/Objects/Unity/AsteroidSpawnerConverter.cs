using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Objects.Unity
{
    public class AsteroidSpawnerConverter : Converter
    {
        [SerializeField] private GameObject _asteroidPrefab;

        [Header("Random Settings")]
        [SerializeField] private int _minSpawnCount;
        [SerializeField] private int _maxSpawnCount;
        [SerializeField] private float _minSpawnTimeDuration;
        [SerializeField] private float _maxSpawnTimeDuration;
        [SerializeField] private float _minSpawnDistance;
        [SerializeField] private float _maxSpawnDistance;
        [SerializeField] private float _minSpawnVelocity;
        [SerializeField] private float _maxSpawnVelocity;
        [SerializeField] private float _minSpawnTorque;
        [SerializeField] private float _maxSpawnTorque;

        [Header("Initial Settings")]
        [SerializeField] private int _initialSpawnCount;
        [SerializeField] private float _initialSpawnDistance;
        [SerializeField] private float _initialSpawnVelocity;
        [SerializeField] private float _initialSpawnTorque;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref AsteroidSpawner spawner, ref AsteroidNextSpawnData nextSpawn) =>
            {
                spawner.Prefab = CreatePrefab(_asteroidPrefab);
                spawner.MinSpawnCount = _minSpawnCount;
                spawner.MaxSpawnCount = _maxSpawnCount;
                spawner.MinSpawnTimeDuration = _minSpawnTimeDuration;
                spawner.MaxSpawnTimeDuration = _maxSpawnTimeDuration;
                spawner.MinSpawnDistance = _minSpawnDistance;
                spawner.MaxSpawnDistance = _maxSpawnDistance;
                spawner.MinSpawnVelocity = _minSpawnVelocity;
                spawner.MaxSpawnVelocity = _maxSpawnVelocity;
                spawner.MinSpawnTorque = _minSpawnTorque;
                spawner.MaxSpawnTorque = _maxSpawnTorque;

                nextSpawn.Prefab = spawner.Prefab;
                nextSpawn.SpawnCount = _initialSpawnCount;
                nextSpawn.SpawnTimeDuration = 0f;
                nextSpawn.SpawnDistance = _initialSpawnDistance;
                nextSpawn.SpawnVelocity = _initialSpawnVelocity;
                nextSpawn.SpawnTorque = _initialSpawnTorque;

                nextSpawn.Counter = 0f;
            });
        }
    }
}