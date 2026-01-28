using System;
using Asteroids.Conversion.Unity;
using Asteroids.Portal;
using Asteroids.Utils;
using Asteroids.Weapons;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Player.Unity
{
    /// <summary>
    /// Конвертер игрока.
    /// </summary>
    public class PlayerConverter : Converter
    {
        [Serializable]
        private class WeaponData
        {
            public GameObject Prefab;
            public float SpawnDistance;

            public int MaxAmmo;
            public float AmmoReloadTime;

            public float ShotReloadTime;
        }

        [Header("Movement")]
        [SerializeField] private float _forwardSpeed;
        [SerializeField] private float _rotationSpeedInDegrees;
        [SerializeField] private float _maxForwardSpeed;
        [SerializeField] private float _maxRotationSpeedInDegrees;

        [Header("Weapons")]
        [SerializeField] private WeaponData _bulletWeapon;
        [SerializeField] private WeaponData _laserWeapon;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref PlayerTag _, ref Teleportable teleportable, ref PlayerScore score, ref PlayerMovementSpeed speed, ref PlayerWeapons weapons) =>
            {
                teleportable.PortalId = 1;

                score.Value = 0;

                speed.ForwardSpeed = _forwardSpeed;
                speed.RotationSpeed = _rotationSpeedInDegrees * Mathf.Deg2Rad;
                speed.MaxForwardSpeed = _maxForwardSpeed;
                speed.MaxRotationSpeed = _maxRotationSpeedInDegrees * Mathf.Deg2Rad;

                weapons.BulletWeapon = CreateWeapon(world, _bulletWeapon);
                weapons.LaserWeapon = CreateWeapon(world, _laserWeapon);
            });
        }

        private ProtoEntity CreateWeapon(ProtoWorld world, WeaponData weaponData)
        {
            ProtoEntity ePrefab = CreatePrefab(weaponData.Prefab);
            ProtoEntity weaponEntity = world.NewEntityWithComponents((ref WeaponTag _, ref WeaponSpawnData spawnData, ref ShotReload shotReload, ref MagazineReload magazineReload) =>
            {
                spawnData.Prefab = ePrefab;
                spawnData.SpawnDistance = weaponData.SpawnDistance;

                shotReload.Counter = weaponData.ShotReloadTime;
                shotReload.ReloadTime = weaponData.ShotReloadTime;

                magazineReload.Ammo = weaponData.MaxAmmo;
                magazineReload.MaxAmmo = weaponData.MaxAmmo;
                magazineReload.Counter = weaponData.AmmoReloadTime;
                magazineReload.ReloadTime = weaponData.AmmoReloadTime;
            });
            return weaponEntity;
        }
    }
}