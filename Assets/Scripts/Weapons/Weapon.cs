using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public struct Weapon
    {
        public ProtoEntity Prefab;
        public float SpawnDistance;
        public float Counter;
        public float ReloadTime;
    }
}