using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Player.Unity
{
    /// <summary>
    /// Конвертер экрана поражения.
    /// </summary>
    public class PlayerLoseScreenHUDConverter : Converter
    {
        [SerializeField] private FormattableTextView _scoreText;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref DisabledTag _, ref LoseScreenViewTag _, ref FormattableTextReference text) =>
            {
                text.FormattableText = _scoreText;
            });
        }
    }
}
