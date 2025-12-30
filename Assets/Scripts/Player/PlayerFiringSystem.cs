using Asteroids.Prefabs;
using Asteroids.Transform;
using Asteroids.Utils;
using Asteroids.Weapons;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    public class PlayerFiringSystem : SystemBase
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
                ref Weapon bulletWeapon = ref _weaponAspect.Weapons.Get(playerWeapons.BulletWeapon);

                bulletWeapon.Counter += dt;

                if (bulletWeapon.Counter < bulletWeapon.ReloadTime)
                {
                    continue;
                }
                bulletWeapon.Counter -= bulletWeapon.ReloadTime;

                if (_playerAspect.IsFiring.Has(e))
                {
                    FireBullet(e, bulletWeapon.Prefab, bulletWeapon.SpawnDistance);
                }
            }
        }

        private void FireBullet(in ProtoEntity player, in ProtoEntity bullet, float spawnDistance)
        {
            ref Position playerPosition = ref _transformAspect.Positions.Get(player);
            ref Rotation playerRotation = ref _transformAspect.Rotations.Get(player);

            Vector2 forward = VectorUtils.ForwardVector(playerRotation.Radians);

            Vector2 spawnPosition = playerPosition.Value + forward * spawnDistance;

            _prefabAspect.InstantiateRequests.Add(player).Prefab = bullet;

            ref SetTransformRequest setTransformRequest = ref _prefabAspect.SetTransformRequests.Add(player);
            setTransformRequest.Position = spawnPosition;
            setTransformRequest.Radians = playerRotation.Radians;
        }
    }
}