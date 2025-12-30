using Asteroids.Conversion.Unity;
using Asteroids.Portal;
using Asteroids.Utils;
using Asteroids.Weapons;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Player.Unity
{
    public class PlayerConverter : Converter
    {
        [Header("Movement")]
        [SerializeField] private float _forwardSpeed;
        [SerializeField] private float _rotationSpeedInDegrees;
        [SerializeField] private float _maxForwardSpeed;
        [SerializeField] private float _maxRotationSpeedInDegrees;

        [Header("Primary Weapon")]
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private float _bulletReloadTime;
        [SerializeField] private float _bulletSpawnDistance;
        [Header("Secondary Weapon")]
        [SerializeField] private GameObject _laserPrefab;
        [SerializeField] private float _laserReloadTime;
        [SerializeField] private float _laserSpawnDistance;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref PlayerTag _, ref TeleportableTag _, ref PlayerMovementSpeed speed, ref PlayerWeapons weapons) =>
            {
                speed.ForwardSpeed = _forwardSpeed;
                speed.RotationSpeed = _rotationSpeedInDegrees * Mathf.Deg2Rad;
                speed.MaxForwardSpeed = _maxForwardSpeed;
                speed.MaxRotationSpeed = _maxRotationSpeedInDegrees * Mathf.Deg2Rad;

                weapons.BulletWeapon = CreateWeapon(world, _bulletPrefab, _bulletReloadTime, _bulletSpawnDistance);
                weapons.LaserWeapon = CreateWeapon(world, _laserPrefab, _laserReloadTime, _laserSpawnDistance);
            });
        }

        private ProtoEntity CreateWeapon(ProtoWorld world, GameObject prefab, float reloadTime, float spawnDistance)
        {
            ProtoEntity ePrefab = CreatePrefab(prefab);
            ProtoEntity weaponEntity = world.NewEntityWithComponents((ref Weapon weapon) =>
            {
                weapon.Prefab = ePrefab;
                weapon.ReloadTime = reloadTime;
                weapon.SpawnDistance = spawnDistance;
            });
            return weaponEntity;
        }
    }
}