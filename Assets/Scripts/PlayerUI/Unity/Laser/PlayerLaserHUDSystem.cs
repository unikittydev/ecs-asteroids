using Asteroids.Player;
using Asteroids.Player.Unity;
using Asteroids.Utils;
using Asteroids.Weapons;
using Leopotam.EcsProto;

namespace Asteroids.PlayerUI.Unity
{
    /// <summary>
    /// Система отображения состояния лазера.
    /// </summary>
    public class PlayerLaserHUDSystem : SystemBase
    {
        [GetAspect] private UIAspect _uiAspect;
        [GetAspect] private PlayerAspect _playerAspect;
        [GetAspect] private WeaponAspect _weaponAspect;

        private IProtoIt _playerIt = ProtoIterator
            .Include<PlayerTag, PlayerWeapons>()
            .Create();

        private IProtoIt _hudIt = ProtoIterator
            .Include<PlayerLaserViewTag, ProgressBarReference, FormattableTextReference>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity playerE in _playerIt)
            {
                PlayerWeapons weapons = _playerAspect.PlayerWeapons.Get(playerE);
                ProtoEntity laser = weapons.LaserWeapon;

                MagazineReload magazineReload = _weaponAspect.MagazineReload.Get(laser);

                bool hasAmmo = magazineReload.Ammo > 0;

                foreach (ProtoEntity hudE in _hudIt)
                {
                    ProgressBarReference progressBar = _uiAspect.ProgressBarReference.Get(hudE);

                    progressBar.ProgressBar.value = hasAmmo ? magazineReload.Ammo : magazineReload.Counter;
                    progressBar.ProgressBar.maxValue = hasAmmo ? magazineReload.MaxAmmo : magazineReload.ReloadTime;

                    FormattableTextReference text = _uiAspect.FormattableTextReference.Get(hudE);

                    text.FormattableText.SetTextFormat(magazineReload.Ammo);
                }
            }
        }
    }
}