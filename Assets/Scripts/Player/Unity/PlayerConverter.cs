using Asteroids.Conversion.Unity;
using Asteroids.Portal;
using Asteroids.Utils;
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
        [Header("Secondary Weapon")]
        [SerializeField] private GameObject _laserPrefab;
        [SerializeField] private float _laserReloadTime;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ProtoEntity e, ref PlayerTag _, ref TeleportableTag _, ref PlayerMovementSpeed speed) =>
            {
                speed.ForwardSpeed = _forwardSpeed;
                speed.RotationSpeed = _rotationSpeedInDegrees * Mathf.Deg2Rad;
                speed.MaxForwardSpeed = _maxForwardSpeed;
                speed.MaxRotationSpeed = _maxRotationSpeedInDegrees * Mathf.Deg2Rad;
            });

            AddPrefab(_bulletPrefab, ePrefab =>
            {
                world.AddComponents(e, (ProtoEntity _, ref TestBullet bullet) =>
                {
                    bullet.BulletPrefab = ePrefab;
                });
            });
        }
    }
}