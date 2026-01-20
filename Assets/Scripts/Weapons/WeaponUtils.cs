
namespace Asteroids.Weapons
{
    public static class WeaponUtils
    {
        public static bool CanShoot(ref ShotReload shotReload, ref MagazineReload magazineReload)
        {
            return shotReload.Counter >= shotReload.ReloadTime && magazineReload.Ammo > 0;
        }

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

        public static void HandleShot(ref ShotReload shotReload, ref MagazineReload magazineReload)
        {
            shotReload.Counter -= shotReload.ReloadTime;
            magazineReload.Ammo--;
        }
    }
}