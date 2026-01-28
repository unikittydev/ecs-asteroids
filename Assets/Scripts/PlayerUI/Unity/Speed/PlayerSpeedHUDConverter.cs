using Asteroids.Conversion.Unity;
using Asteroids.Player.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.PlayerUI.Unity
{
    /// <summary>
    /// Конвертер вью скорости игрока.
    /// </summary>
    public class PlayerSpeedHUDConverter : Converter
    {
        [SerializeField] private FormattableTextView _text;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref FormattableTextReference text, ref PlayerSpeedViewTag _) =>
            {
                text.FormattableText = _text;
            });
        }
    }
}