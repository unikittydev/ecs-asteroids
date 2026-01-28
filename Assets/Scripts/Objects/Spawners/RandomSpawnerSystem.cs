using Asteroids.Physics;
using Asteroids.Prefabs;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects.Spawners
{
    /// <summary>
    /// Система случайного спавна объектов.
    /// </summary>
    public class RandomSpawnerSystem : SystemBase
    {
        [GetAspect] private SpawnerAspect _spawnerAspect;
        [GetAspect] private PrefabAspect _prefabAspect;
        [GetAspect] private PhysicsAspect _physicsAspect;

        private IProtoIt _it = ProtoIterator
            .Include<SpawnerWave, NextSpawnData>()
            .Create();

        private IRandomService _random;

        protected override void Init(IProtoSystems systems)
        {
            _random = systems.GetService<IRandomService>();
        }

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                ref NextSpawnData nextSpawn = ref _spawnerAspect.NextSpawnData.Get(e);

                nextSpawn.Counter += Time.DeltaTime;

                if (nextSpawn.Counter >= nextSpawn.SpawnTimeDuration)
                {
                    Spawn(e, nextSpawn);
                    RefreshSpawnerNextData(e, ref nextSpawn);
                }
            }
        }

        private void Spawn(in ProtoEntity e, NextSpawnData nextSpawn)
        {
            for (int i = 0; i < nextSpawn.SpawnCount; i++)
            {
                Vector2 positionFrom = _random.UnitVector() * nextSpawn.SpawnDistance;
                Vector2 positionTo = _random.UnitVector() * nextSpawn.SpawnDistance;

                float rotation = nextSpawn.RandomizeRotation ? _random.RangeFloat(0f, MathUtils.TAU) : 0f;

                ProtoEntity eRequest = World.NewEntity();
                _prefabAspect.AddInstantiatePrefabRequest(eRequest, nextSpawn.Prefab);
                _prefabAspect.AddSetTransformRequest(eRequest, positionFrom, rotation);

                if (_spawnerAspect.SpawnerVelocitiesData.Has(e))
                {
                    NextSpawnVelocitiesData velocitiesData = _spawnerAspect.NextSpawnVelocitiesData.Get(e);

                    Vector2 velocity = VectorUtils.Normalize(positionTo - positionFrom) * velocitiesData.SpawnVelocity;
                    float torque = velocitiesData.SpawnTorque;

                    _physicsAspect.AddSetVelocitiesRequest(eRequest, velocity, torque);
                }
            }
        }

        private void RefreshSpawnerNextData(in ProtoEntity e, ref NextSpawnData nextSpawn)
        {
            SpawnerWave spawnerWave = _spawnerAspect.SpawnerWave.Get(e);

            nextSpawn.Prefab = spawnerWave.Prefab;
            nextSpawn.SpawnCount = _random.RangeInt(spawnerWave.MinSpawnCount, spawnerWave.MaxSpawnCount);
            nextSpawn.SpawnTimeDuration = _random.RangeFloat(spawnerWave.MinSpawnTimeDuration, spawnerWave.MaxSpawnTimeDuration);
            nextSpawn.SpawnDistance = _random.RangeFloat(spawnerWave.MinSpawnDistance, spawnerWave.MaxSpawnDistance);
            nextSpawn.RandomizeRotation = spawnerWave.RandomizeRotation;

            if (_spawnerAspect.NextSpawnVelocitiesData.Has(e))
            {
                ref NextSpawnVelocitiesData nextSpawnVelocitiesData = ref _spawnerAspect.NextSpawnVelocitiesData.Get(e);
                SpawnerVelocitiesData velocitiesData = _spawnerAspect.SpawnerVelocitiesData.Get(e);

                nextSpawnVelocitiesData.SpawnVelocity = _random.RangeFloat(velocitiesData.MinSpawnVelocity, velocitiesData.MaxSpawnVelocity);
                nextSpawnVelocitiesData.SpawnTorque = _random.RangeFloat(velocitiesData.MinSpawnTorque, velocitiesData.MaxSpawnTorque);
            }

            nextSpawn.Counter = 0f;
        }
    }
}