using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public class WeaponAspect : AspectBase
    {
        [CreatePool] public ProtoPool<Weapon> Weapons;
        [CreatePool] public ProtoPool<Bullet> Bullets;
        [CreatePool] public ProtoPool<InitializeBulletRequest> InitializeBulletRequests;
    }
}