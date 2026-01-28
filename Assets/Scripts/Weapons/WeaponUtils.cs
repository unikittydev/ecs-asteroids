
namespace Asteroids.Weapons
{
    /// <summary>
    /// Вспомогательный класс для стрельбы из оружий.
    /// </summary>
    public static class WeaponUtils
    {
        /// <summary>
        /// Можно ли совершить выстрел?
        /// </summary>
        public static bool CanShoot(ref ShotReload shotReload, ref MagazineReload magazineReload)
        {
            return shotReload.Counter >= shotReload.ReloadTime && magazineReload.Ammo > 0;
        }

        /// <summary>
        /// Обновить все перезарядки.
        /// </summary>
        public static void UpdateReload(ref ShotReload shotReload, ref MagazineReload magazineReload, float dt)
        {
            if (magazineReload.Ammo == 0)
            {
                magazineReload.Counter += dt;
            }
            if (magazineReload.Counter >= magazineReload.ReloadTime)
            {
                magazineReload.Ammo = magazineReload.MaxAmmo;
                magazineReload.Counter = 0f;
            }
            if (shotReload.Counter < shotReload.ReloadTime)
            {
                shotReload.Counter += dt;
            }
        }

        /// <summary>
        /// Обновить магазин и счётчик при выстреле.
        /// </summary>
        public static void HandleShot(ref ShotReload shotReload, ref MagazineReload magazineReload)
        {
            shotReload.Counter -= shotReload.ReloadTime;
            magazineReload.Ammo--;
        }
    }
}