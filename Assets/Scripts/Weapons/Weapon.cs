using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public struct WeaponTag
    {

    }

    public struct WeaponSpawnData
    {
        public ProtoEntity Prefab;
        public float SpawnDistance;
    }

    public struct ShotReload
    {
        public float Counter;
        public float ReloadTime;
    }

    public struct MagazineReload
    {
        public int Ammo;
        public int MaxAmmo;
        public float Counter;
        public float ReloadTime;
    }
}