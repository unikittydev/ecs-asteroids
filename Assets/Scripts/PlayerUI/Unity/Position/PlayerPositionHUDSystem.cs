using Asteroids.Player;
using Asteroids.Player.Unity;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.PlayerUI.Unity
{
    /// <summary>
    /// Система отображения позиции игрока.
    /// </summary>
    public class PlayerPositionHUDSystem : SystemBase
    {
        [GetAspect]
        private UIAspect _uiAspect;
        [GetAspect]
        private TransformAspect _transformAspect;

        private IProtoIt _playerIt = ProtoIterator
            .Include<PlayerTag, Position, Rotation>()
            .Create();

        private IProtoIt _hudIt = ProtoIterator
            .Include<PlayerPositionViewTag, FormattableTextReference>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity playerE in _playerIt)
            {
                Position position = _transformAspect.Position.Get(playerE);
                Rotation rotation = _transformAspect.Rotation.Get(playerE);

                foreach (ProtoEntity hudE in _hudIt)
                {
                    FormattableTextReference text = _uiAspect.FormattableTextReference.Get(hudE);

                    text.FormattableText.SetTextFormat(position.Value.X, position.Value.Y, rotation.Radians * Mathf.Rad2Deg);
                }
            }
        }
    }
}