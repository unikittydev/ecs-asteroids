using Asteroids.Conversion.Unity;
using Asteroids.Portal;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Weapons.Unity
{
    /// <summary>
    /// Конвертер пули.
    /// </summary>
    public class BulletConverter : Converter
    {
        [SerializeField] private float _initialSpeed;
        [SerializeField] private int _damage;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref Bullet bullet, ref Teleportable teleportable, ref InitializeBulletRequest _) =>
            {
                bullet.InitialSpeed = _initialSpeed;
                bullet.Damage = _damage;

                teleportable.PortalId = 1;
            });
        }
    }
}
