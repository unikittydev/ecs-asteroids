using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    /// <summary>
    /// Данные о снаряде оружия.
    /// </summary>
    public struct WeaponSpawnData
    {
        public ProtoEntity Prefab;
        public float SpawnDistance;
    }

    /// <summary>
    /// Перезарядка выстрела.
    /// </summary>
    public struct ShotReload
    {
        /// <summary>
        /// Счётчик.
        /// </summary>
        public float Counter;
        /// <summary>
        /// Длительность.
        /// </summary>
        public float ReloadTime;
    }

    /// <summary>
    /// Перезарядка магазина
    /// </summary>
    public struct MagazineReload
    {
        /// <summary>
        /// Текущий размер магазина.
        /// </summary>
        public int Ammo;
        /// <summary>
        /// Макс. размер магазина.
        /// </summary>
        public int MaxAmmo;
        /// <summary>
        /// Счётчик.
        /// </summary>
        public float Counter;
        /// <summary>
        /// Длительность.
        /// </summary>
        public float ReloadTime;
    }
}