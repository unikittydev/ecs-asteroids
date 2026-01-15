using System;
using Asteroids.Physics;
using Asteroids.Prefabs;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class AsteroidDestructionSystem : SystemBase
    {
        [GetAspect] private EntityAspect _entityAspect;
        [GetAspect] private TransformAspect _transformAspect;
        [GetAspect] private PhysicsBodyAspect _physicsBodyAspect;
        [GetAspect] private AsteroidAspect _asteroidAspect;

        private IProtoIt _it = ProtoIterator.Include<AsteroidTag, IsDeadTag>().Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                _entityAspect.DestroyRequests.Add(e).EntityToDestroy = e;

                Position position = _transformAspect.Positions.Get(e);
                Velocity velocity = _physicsBodyAspect.Velocities.Get(e);

                if (!_asteroidAspect.AsteroidSpawnData.Has(e))
                {
                    continue;
                }
                AsteroidSpawnData spawnData = _asteroidAspect.AsteroidSpawnData.Get(e);

                for (int i = 0; i < spawnData.SpawnCount; i++)
                {
                    int index = i;

                    World.NewEntityWithComponents((ProtoEntity eRequest, ref DestroyEntityRequest destroyRequest, ref InstantiatePrefabRequest prefabRequest, ref SetTransformRequest transformRequest, ref SetVelocitiesRequest velocitiesRequest) =>
                    {
                        destroyRequest.EntityToDestroy = eRequest;

                        prefabRequest.Prefab = spawnData.ChildAsteroid;

                        float angle = (float)index / spawnData.SpawnCount * 2f * MathF.PI;
                        Vector2 direction = VectorUtils.VectorFromAngle(angle);

                        transformRequest.Position = position.Value + direction * spawnData.SpawnDistance;

                        velocitiesRequest.InitialVelocity = velocity.Value + direction * spawnData.SpawnSpeed;
                    });
                }
            }
        }
    }
}