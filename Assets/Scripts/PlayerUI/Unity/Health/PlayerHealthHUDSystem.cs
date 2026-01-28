using Asteroids.Objects.HealthSystem;
using Asteroids.Player;
using Asteroids.Player.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.PlayerUI.Unity
{
    /// <summary>
    /// Система отображения здоровья игрока.
    /// </summary>
    public class PlayerHealthHUDSystem : SystemBase
    {
        [GetAspect] private UIAspect _uiAspect;
        [GetAspect] private HealthAspect _healthAspect;

        private IProtoIt _playerIt = ProtoIterator
            .Include<PlayerTag, Health, MaxHealth>()
            .Create();

        private IProtoIt _hudIt = ProtoIterator
            .Include<PlayerHealthViewTag, ProgressBarReference>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity playerE in _playerIt)
            {
                Health health = _healthAspect.Health.Get(playerE);
                MaxHealth maxHealth = _healthAspect.MaxHealth.Get(playerE);

                foreach (ProtoEntity hudE in _hudIt)
                {
                    ProgressBarReference progressBar = _uiAspect.ProgressBarReference.Get(hudE);

                    progressBar.ProgressBar.maxValue = maxHealth.Value;
                    progressBar.ProgressBar.value = health.Value;
                }
            }
        }
    }
}