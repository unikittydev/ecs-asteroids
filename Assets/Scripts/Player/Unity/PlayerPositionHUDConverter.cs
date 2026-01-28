using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Player.Unity
{
    /// <summary>
    /// Конвертер вью позиции игрока.
    /// </summary>
    public class PlayerPositionHUDConverter : Converter
    {
        [SerializeField] private FormattableTextView _text;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref FormattableTextReference text, ref PositionViewTag _) =>
            {
                text.FormattableText = _text;
            });
        }
    }
}