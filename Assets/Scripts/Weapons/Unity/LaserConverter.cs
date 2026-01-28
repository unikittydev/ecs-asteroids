using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Weapons.Unity
{
    /// <summary>
    /// Конвертер лазера.
    /// </summary>
    public class LaserConverter : Converter
    {
        [SerializeField] private int _damage;
        [SerializeField] private float _lifetime;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref Laser laser) =>
            {
                laser.Damage = _damage;
                laser.Lifetime = _lifetime;
                laser.Counter = 0f;
            });
        }
    }
}
