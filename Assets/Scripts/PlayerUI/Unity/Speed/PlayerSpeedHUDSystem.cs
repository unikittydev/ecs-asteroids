using Asteroids.Physics;
using Asteroids.Player;
using Asteroids.Player.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.PlayerUI.Unity
{
    /// <summary>
    /// Система отображения скорости игрока.
    /// </summary>
    public class PlayerSpeedHUDSystem : SystemBase
    {
        [GetAspect]
        private UIAspect _uiAspect;
        [GetAspect]
        private PhysicsAspect _physicsAspect;

        private IProtoIt _playerIt = ProtoIterator
            .Include<PlayerTag, Velocity>()
            .Create();

        private IProtoIt _hudIt = ProtoIterator
            .Include<PlayerSpeedViewTag, FormattableTextReference>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity playerE in _playerIt)
            {
                Velocity velocity = _physicsAspect.Velocity.Get(playerE);

                foreach (ProtoEntity hudE in _hudIt)
                {
                    FormattableTextReference text = _uiAspect.FormattableTextReference.Get(hudE);

                    text.FormattableText.SetTextFormat(VectorUtils.Magnitude(velocity.Value));
                }
            }
        }
    }
}