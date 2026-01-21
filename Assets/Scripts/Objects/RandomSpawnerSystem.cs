using Asteroids.Physics;
using Asteroids.Prefabs;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class RandomSpawnerSystem : SystemBase
    {
        [GetAspect] private SpawnerAspect _spawnerAspect;
        [GetAspect] private PrefabAspect _prefabAspect;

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
                    SpawnAsteroids(e, nextSpawn);
                    RefreshSpawnerNextData(e, ref nextSpawn);
                }
            }
        }

        private void SpawnAsteroids(in ProtoEntity e, NextSpawnData nextSpawn)
        {
            for (int i = 0; i < nextSpawn.SpawnCount; i++)
            {
                Vector2 positionFrom = _random.UnitVector() * nextSpawn.SpawnDistance;
                Vector2 positionTo = _random.UnitVector() * nextSpawn.SpawnDistance;

                float rotation = _random.RangeFloat(0f, MathUtils.TAU);

                ProtoEntity eRequest = World.NewEntityWithComponents((ref InstantiatePrefabRequest instantiatePrefabRequest, ref SetTransformRequest setTransformRequest) =>
                {
                    instantiatePrefabRequest.Prefab = nextSpawn.Prefab;

                    setTransformRequest.Position = positionFrom;
                    setTransformRequest.Radians = rotation;
                });

                if (_spawnerAspect.SpawnerVelocitiesData.Has(e))
                {
                    NextSpawnVelocitiesData velocitiesData = _spawnerAspect.NextSpawnVelocitiesData.Get(e);

                    Vector2 velocity = VectorUtils.Normalize(positionTo - positionFrom) * velocitiesData.SpawnVelocity;
                    float torque = velocitiesData.SpawnTorque;

                    World.AddComponents(eRequest, (ref SetVelocitiesRequest setVelocitiesRequest) =>
                    {
                        setVelocitiesRequest.InitialVelocity = velocity;
                        setVelocitiesRequest.InitialTorque = torque;
                    });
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