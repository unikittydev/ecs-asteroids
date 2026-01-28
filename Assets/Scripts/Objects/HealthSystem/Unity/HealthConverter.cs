using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Objects.HealthSystem.Unity
{
    /// <summary>
    /// Конвертер объектов со здоровьем.
    /// </summary>
    public class HealthConverter : Converter
    {
        [Header("Health")]
        [SerializeField] private int _maxHealth;
        [SerializeField] private int _initialHealth;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref MaxHealth maxHealth, ref Health health) =>
            {
                maxHealth.Value = _maxHealth;
                health.Value = _initialHealth;
            });
        }
    }
}