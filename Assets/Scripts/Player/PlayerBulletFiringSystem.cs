using Asteroids.Prefabs;
using Asteroids.Transform;
using Asteroids.Utils;
using Asteroids.Weapons;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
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