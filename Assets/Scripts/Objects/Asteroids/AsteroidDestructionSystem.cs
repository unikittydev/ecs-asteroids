using System;
using Asteroids.Objects.HealthSystem;
using Asteroids.Physics;
using Asteroids.Prefabs;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects.Asteroids
{
    /// <summary>
    /// Система уничтожения астероидов и разбиения на части.
    /// </summary>
    public class AsteroidDestructionSystem : SystemBase
    {
        [GetAspect] private TransformAspect _transformAspect;
        [GetAspect] private PhysicsAspect _physicsAspect;
        [GetAspect] private AsteroidAspect _asteroidAspect;
        [GetAspect] private PrefabAspect _prefabAspect;

        private IProtoIt _it = ProtoIterator
            .Include<AsteroidTag, IsDeadTag>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                Position position = _transformAspect.Positions.Get(e);
                Velocity velocity = _physicsAspect.Velocities.Get(e);

                if (!_asteroidAspect.AsteroidSpawnData.Has(e))
                {
                    continue;
                }
                AsteroidSpawnData spawnData = _asteroidAspect.AsteroidSpawnData.Get(e);

                for (int i = 0; i < spawnData.SpawnCount; i++)
                {
                    float angle = (float)i / spawnData.SpawnCount * 2f * MathF.PI;
                    Vector2 direction = VectorUtils.VectorFromAngle(angle);
                    Vector2 transformPosition = position.Value + direction * spawnData.SpawnDistance;

                    Vector2 initialVelocity = velocity.Value + direction * spawnData.SpawnSpeed;

                    ProtoEntity eRequest = World.NewEntity();
                    _prefabAspect.AddInstantiatePrefabRequest(eRequest, spawnData.ChildAsteroid);
                    _prefabAspect.AddSetTransformRequest(eRequest, transformPosition, 0f);
                    _physicsAspect.AddSetVelocitiesRequest(eRequest, initialVelocity, 0f);

                    World.AddComponents(eRequest, (ref DestroyEntityRequest destroyRequest) =>
                    {
                        destroyRequest.EntityToDestroy = eRequest;
                    });
                }
            }
        }
    }
}