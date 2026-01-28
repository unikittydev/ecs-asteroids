using Asteroids.Objects.HealthSystem;
using Asteroids.Player;
using Asteroids.Player.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.PlayerUI.Unity
{
    /// <summary>
    /// Система отображения экрана поражения игрока.
    /// </summary>
    public class PlayerLoseScreenHUDSystem : SystemBase
    {
        [GetAspect] private EntityAspect _entityAspect;
        [GetAspect] private PlayerAspect _playerAspect;
        [GetAspect] private UIAspect _uiAspect;

        private IProtoIt _deadPlayerIt = ProtoIterator
            .Include<PlayerTag, IsDeadTag, PlayerScore>()
            .Create();

        private IProtoIt _hudId = ProtoIterator
            .Include<PlayerLoseScreenViewTag, FormattableTextReference>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity playerE in _deadPlayerIt)
            {
                PlayerScore score = _playerAspect.PlayerScore.Get(playerE);

                foreach (ProtoEntity hudE in _hudId)
                {
                    _entityAspect.DisabledTag.TryDel(hudE);
                    FormattableTextReference text = _uiAspect.FormattableTextReference.Get(hudE);
                    text.FormattableText.SetTextFormat(score.Value);
                }
            }
        }
    }
}