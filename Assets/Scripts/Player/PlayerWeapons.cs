using Leopotam.EcsProto;

namespace Asteroids.Player
{
    /// <summary>
    /// Орудия игрока (лазер и пули).
    /// </summary>
    public struct PlayerWeapons
    {
        public ProtoEntity BulletWeapon;
        public ProtoEntity LaserWeapon;
    }
}