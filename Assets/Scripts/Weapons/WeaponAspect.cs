using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public class WeaponAspect : AspectBase
    {
        [CreatePool] public ProtoPool<WeaponTag> WeaponTags;
        [CreatePool] public ProtoPool<WeaponSpawnData> WeaponSpawnDatas;
        [CreatePool] public ProtoPool<ShotReload> ShotReloads;
        [CreatePool] public ProtoPool<MagazineReload> MagazineReloads;
        [CreatePool] public ProtoPool<Bullet> Bullets;
        [CreatePool] public ProtoPool<Laser> Lasers;
        [CreatePool] public ProtoPool<InitializeBulletRequest> InitializeBulletRequests;
        [CreatePool] public ProtoPool<InitializeLaserRequest> InitializeLaserRequests;
    }
}