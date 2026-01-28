using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public class WeaponAspect : AspectBase
    {
        [CreatePool] public ProtoPool<WeaponTag> WeaponTag;
        [CreatePool] public ProtoPool<WeaponSpawnData> WeaponSpawnData;
        [CreatePool] public ProtoPool<ShotReload> ShotReload;
        [CreatePool] public ProtoPool<MagazineReload> MagazineReload;
        [CreatePool] public ProtoPool<Bullet> Bullet;
        [CreatePool] public ProtoPool<Laser> Laser;
        [CreatePool] public ProtoPool<InitializeBulletRequest> InitializeBulletRequest;
    }
}