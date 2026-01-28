using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using UnityEngine.UI;

namespace Asteroids.Player.Unity
{
    /// <summary>
    /// Конвертер вью здоровья игрока.
    /// </summary>
    public class PlayerHealthHUDConverter : Converter
    {
        [SerializeField] private Slider _health;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref ProgressBarReference progressBar, ref HealthViewTag _) =>
            {
                progressBar.ProgressBar = _health;
            });
        }
    }
}