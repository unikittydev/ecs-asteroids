using Asteroids.Physics;
using Asteroids.Prefabs;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class AsteroidSpawnerSystem : SystemBase
    {
        [GetAspect] private AsteroidAspect _asteroidAspect;
        [GetAspect] private PrefabAspect _prefabAspect;

        private IProtoIt _it = ProtoIterator
            .Include<AsteroidSpawner, AsteroidNextSpawnData>()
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
                ref AsteroidNextSpawnData nextSpawn = ref _asteroidAspect.AsteroidSpawnersNext.Get(e);

                nextSpawn.Counter += Time.DeltaTime;

                if (nextSpawn.Counter >= nextSpawn.SpawnTimeDuration)
                {
                    SpawnAsteroids(nextSpawn);
                    RefreshSpawnerNextData(e, ref nextSpawn);
                }
            }
        }

        private void SpawnAsteroids(AsteroidNextSpawnData nextSpawn)
        {
            for (int i = 0; i < nextSpawn.SpawnCount; i++)
            {
                Vector2 positionFrom = _random.UnitVector() * nextSpawn.SpawnDistance;
                Vector2 positionTo = _random.UnitVector() * nextSpawn.SpawnDistance;

                float rotation = _random.RangeFloat(0f, MathUtils.TAU);

                Vector2 velocity = VectorUtils.Normalize(positionTo - positionFrom) * nextSpawn.SpawnVelocity;
                float torque = nextSpawn.SpawnTorque;

                World.NewEntityWithComponents((
                    ref InstantiatePrefabRequest instantiatePrefabRequest,
                    ref SetTransformRequest setTransformRequest,
                    ref SetVelocitiesRequest setVelocitiesRequest) =>
                {
                    instantiatePrefabRequest.Prefab = nextSpawn.Prefab;

                    setTransformRequest.Position = positionFrom;
                    setTransformRequest.Radians = rotation;

                    setVelocitiesRequest.InitialVelocity = velocity;
                    setVelocitiesRequest.InitialTorque = torque;
                });

            }
        }

        private void RefreshSpawnerNextData(in ProtoEntity e, ref AsteroidNextSpawnData nextSpawn)
        {
            AsteroidSpawner spawner = _asteroidAspect.AsteroidSpawners.Get(e);

            nextSpawn.Prefab = spawner.Prefab;
            nextSpawn.SpawnCount = _random.RangeInt(spawner.MinSpawnCount, spawner.MaxSpawnCount);
            nextSpawn.SpawnTimeDuration = _random.RangeFloat(spawner.MinSpawnTimeDuration, spawner.MaxSpawnTimeDuration);
            nextSpawn.SpawnDistance = _random.RangeFloat(spawner.MinSpawnDistance, spawner.MaxSpawnDistance);
            nextSpawn.SpawnVelocity = _random.RangeFloat(spawner.MinSpawnVelocity, spawner.MaxSpawnVelocity);
            nextSpawn.SpawnTorque = _random.RangeFloat(spawner.MinSpawnTorque, spawner.MaxSpawnTorque);

            nextSpawn.Counter = 0f;
        }
    }
}