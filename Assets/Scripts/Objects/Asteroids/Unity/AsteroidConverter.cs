using Asteroids.Conversion.Unity;
using Asteroids.Objects.HealthSystem;
using Asteroids.Portal;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Objects.Asteroids.Unity
{
    /// <summary>
    /// Конвертер астероидов.
    /// </summary>
    public class AsteroidConverter : Converter
    {
        [SerializeField] private GameObject _childAsteroid;
        [SerializeField] private int _spawnCount;
        [SerializeField] private float _spawnDistance;
        [SerializeField] private float _spawnSpeed;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref AsteroidTag _, ref ObstacleTag _, ref DestroyOnDeadTag _, ref Teleportable teleportable) =>
            {
                teleportable.PortalId = 2;
            });

            if (_childAsteroid != null)
            {
                world.AddComponents(e, (ref AsteroidSpawnData spawnData) =>
                {
                    spawnData.ChildAsteroid = CreatePrefab(_childAsteroid);
                    spawnData.SpawnCount = _spawnCount;
                    spawnData.SpawnDistance = _spawnDistance;
                    spawnData.SpawnSpeed = _spawnSpeed;
                });
            }
        }
    }
}