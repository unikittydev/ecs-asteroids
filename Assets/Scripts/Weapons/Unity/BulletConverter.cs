using Asteroids.Conversion.Unity;
using Asteroids.Portal;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Weapons.Unity
{
    public class BulletConverter : Converter
    {
        [SerializeField] private float _initialSpeed;
        [SerializeField] private int _damage;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref Bullet bullet, ref InitializeBulletRequest _, ref TeleportableTag _) =>
            {
                bullet.InitialSpeed = _initialSpeed;
                bullet.Damage = _damage;
            });
        }
    }
}
