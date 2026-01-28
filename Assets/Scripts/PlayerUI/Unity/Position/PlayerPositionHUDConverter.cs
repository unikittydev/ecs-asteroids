using Asteroids.Conversion.Unity;
using Asteroids.Player.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.PlayerUI.Unity
{
    /// <summary>
    /// Конвертер вью позиции игрока.
    /// </summary>
    public class PlayerPositionHUDConverter : Converter
    {
        [SerializeField] private FormattableTextView _text;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref FormattableTextReference text, ref PlayerPositionViewTag _) =>
            {
                text.FormattableText = _text;
            });
        }
    }
}