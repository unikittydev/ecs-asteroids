using Asteroids.Objects.HealthSystem;
using Asteroids.Prefabs;
using Asteroids.Transform;
using Asteroids.Utils;
using Asteroids.Weapons;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    /// <summary>
    /// Система стрельбы лазером.
    /// </summary>
    public class PlayerLaserFiringSystem : SystemBase
    {
        [GetAspect] private PlayerAspect _playerAspect;
        [GetAspect] private TransformAspect _transformAspect;
        [GetAspect] private PrefabAspect _prefabAspect;
        [GetAspect] private EntityAspect _entityAspect;
        [GetAspect] private WeaponAspect _weaponAspect;

        private IProtoIt _it = ProtoIterator
            .Include<PlayerTag, PlayerWeapons, Position, Rotation>()
            .Exclude<IsDeadTag>()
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

            ProtoEntity eRequest = World.NewEntity();
            _prefabAspect.AddInstantiatePrefabRequest(eRequest, prefab);
            _prefabAspect.AddSetTransformRequest(eRequest, spawnPosition, 0f, player);
            _entityAspect.AddSetOwnerRequest(eRequest, player);
        }
    }
}