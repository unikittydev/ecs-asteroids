using Asteroids.Prefabs;
using Asteroids.Transform;
using Asteroids.Utils;
using Asteroids.Weapons;
using Leopotam.EcsProto;

namespace Asteroids.Player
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

    public class PlayerLaserFiringSystem : SystemBase
    {
        [GetAspect] private PlayerAspect _playerAspect;
        [GetAspect] private TransformAspect _transformAspect;
        [GetAspect] private PrefabAspect _prefabAspect;
        [GetAspect] private WeaponAspect _weaponAspect;

        private IProtoIt _it = ProtoIterator
            .Include<PlayerTag, PlayerWeapons, Position, Rotation>()
            .Create();

        protected override void Run()
        {
            float dt = Time.DeltaTime;

            foreach (ProtoEntity e in _it)
            {
                PlayerWeapons playerWeapons = _playerAspect.PlayerWeapons.Get(e);
                ProtoEntity weaponE = playerWeapons.LaserWeapon;

                WeaponSpawnData laserWeapon = _weaponAspect.WeaponSpawnDatas.Get(weaponE);
                ref ShotReload shotReload = ref _weaponAspect.ShotReloads.Get(weaponE);
                ref MagazineReload magazineReload = ref _weaponAspect.MagazineReloads.Get(weaponE);

                WeaponUtils.UpdateReload(ref shotReload, ref magazineReload, dt);

                if (_playerAspect.IsFiringAbility.Has(e) && WeaponUtils.CanShoot(ref shotReload, ref magazineReload))
                {
                    FireLaser(e, laserWeapon.Prefab, laserWeapon.SpawnDistance);

                    WeaponUtils.HandleShot(ref shotReload, ref magazineReload);
                }
            }
        }

        private void FireLaser(in ProtoEntity player, in ProtoEntity prefab, in float spawnDistance)
        {
            Vector2 spawnPosition = Vector2.Forward * spawnDistance;

            _prefabAspect.InstantiateRequests.Add(player).Prefab = prefab;

            ref SetTransformRequest setTransformRequest = ref _prefabAspect.SetTransformRequests.Add(player);
            setTransformRequest.Parent = player;
            setTransformRequest.Position = spawnPosition;
            setTransformRequest.Radians = 0f;
        }
    }

    public class PlayerBulletFiringSystem : SystemBase
    {
        [GetAspect] private PlayerAspect _playerAspect;
        [GetAspect] private TransformAspect _transformAspect;
        [GetAspect] private PrefabAspect _prefabAspect;
        [GetAspect] private WeaponAspect _weaponAspect;

        private IProtoIt _it = ProtoIterator
            .Include<PlayerTag, PlayerWeapons, Position, Rotation>()
            .Create();

        protected override void Run()
        {
            float dt = Time.DeltaTime;

            foreach (ProtoEntity e in _it)
            {
                PlayerWeapons playerWeapons = _playerAspect.PlayerWeapons.Get(e);
                ProtoEntity weaponE = playerWeapons.BulletWeapon;

                WeaponSpawnData bulletWeapon = _weaponAspect.WeaponSpawnDatas.Get(weaponE);
                ref ShotReload shotReload = ref _weaponAspect.ShotReloads.Get(weaponE);
                ref MagazineReload magazineReload = ref _weaponAspect.MagazineReloads.Get(weaponE);

                WeaponUtils.UpdateReload(ref shotReload, ref magazineReload, dt);

                if (_playerAspect.IsFiringMain.Has(e) && WeaponUtils.CanShoot(ref shotReload, ref magazineReload))
                {
                    FireBullet(e, bulletWeapon.Prefab, bulletWeapon.SpawnDistance);

                    WeaponUtils.HandleShot(ref shotReload, ref magazineReload);
                }
            }
        }

        private void FireBullet(in ProtoEntity player, in ProtoEntity prefab, float spawnDistance)
        {
            ref Position playerPosition = ref _transformAspect.Positions.Get(player);
            ref Rotation playerRotation = ref _transformAspect.Rotations.Get(player);

            Vector2 forward = VectorUtils.ForwardVector(playerRotation.Radians);

            Vector2 spawnPosition = playerPosition.Value + forward * spawnDistance;

            _prefabAspect.InstantiateRequests.Add(player).Prefab = prefab;

            ref SetTransformRequest setTransformRequest = ref _prefabAspect.SetTransformRequests.Add(player);
            setTransformRequest.Position = spawnPosition;
            setTransformRequest.Radians = playerRotation.Radians;
        }
    }
}