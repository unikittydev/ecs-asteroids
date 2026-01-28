using Asteroids.Objects.HealthSystem;
using Asteroids.Prefabs;
using Asteroids.Transform;
using Asteroids.Utils;
using Asteroids.Weapons;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    /// <summary>
    /// Система стрельбы пулями.
    /// </summary>
    public class PlayerBulletFiringSystem : SystemBase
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
                ProtoEntity weaponE = playerWeapons.BulletWeapon;

                WeaponSpawnData bulletWeapon = _weaponAspect.WeaponSpawnData.Get(weaponE);
                ref ShotReload shotReload = ref _weaponAspect.ShotReload.Get(weaponE);
                ref MagazineReload magazineReload = ref _weaponAspect.MagazineReload.Get(weaponE);

                WeaponUtils.UpdateReload(ref shotReload, ref magazineReload, dt);

                if (_playerAspect.IsFiringBulletsTag.Has(e) && WeaponUtils.CanShoot(ref shotReload, ref magazineReload))
                {
                    FireBullet(e, bulletWeapon.Prefab, bulletWeapon.SpawnDistance);

                    WeaponUtils.HandleShot(ref shotReload, ref magazineReload);
                }
            }
        }

        private void FireBullet(in ProtoEntity player, in ProtoEntity prefab, float spawnDistance)
        {
            ref Position playerPosition = ref _transformAspect.Position.Get(player);
            ref Rotation playerRotation = ref _transformAspect.Rotation.Get(player);

            Vector2 forward = VectorUtils.ForwardVector(playerRotation.Radians);

            Vector2 spawnPosition = playerPosition.Value + forward * spawnDistance;

            ProtoEntity eRequest = World.NewEntity();
            _prefabAspect.AddInstantiatePrefabRequest(eRequest, prefab);
            _prefabAspect.AddSetTransformRequest(eRequest, spawnPosition, playerRotation.Radians);
            _entityAspect.AddSetOwnerRequest(eRequest, player);
        }
    }
}