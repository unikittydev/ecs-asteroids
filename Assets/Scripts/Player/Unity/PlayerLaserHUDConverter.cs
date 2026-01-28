using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using UnityEngine.UI;

namespace Asteroids.Player.Unity
{
    /// <summary>
    /// Конвертер вью лазера.
    /// </summary>
    public class PlayerLaserHUDConverter : Converter
    {
        [SerializeField] private Slider _slider;
        [SerializeField] private FormattableTextView _text;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref ProgressBarReference progressBar, ref FormattableTextReference text, ref LaserViewTag _) =>
            {
                progressBar.ProgressBar = _slider;
                text.FormattableText = _text;
            });
        }
    }
}