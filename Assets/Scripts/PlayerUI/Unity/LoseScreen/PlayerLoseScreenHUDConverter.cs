using Asteroids.Conversion.Unity;
using Asteroids.Player.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.PlayerUI.Unity
{
    /// <summary>
    /// Конвертер экрана поражения.
    /// </summary>
    public class PlayerLoseScreenHUDConverter : Converter
    {
        [SerializeField] private FormattableTextView _scoreText;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref DisabledTag _, ref PlayerLoseScreenViewTag _, ref FormattableTextReference text) =>
            {
                text.FormattableText = _scoreText;
            });
        }
    }
}
