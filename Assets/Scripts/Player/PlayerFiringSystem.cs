using Asteroids.Prefabs;
using Asteroids.Transform;
using Asteroids.Utils;
using Asteroids.Weapons;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    public class PlayerFiringSystem : SystemBase
    {
        private PlayerAspect _playerAspect;
        private TransformAspect _transformAspect;
        private PrefabAspect _prefabAspect;
        private WeaponAspect _weaponAspect;

        private IProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _playerAspect = world.Aspect<PlayerAspect>();
            _transformAspect = world.Aspect<TransformAspect>();
            _prefabAspect = world.Aspect<PrefabAspect>();
            _weaponAspect = world.Aspect<WeaponAspect>();

            _it = world
                .Iterator()
                .Include<PlayerTag, IsFiringTag, PlayerWeapons, Position, Rotation>()
                .Create();
        }

        protected override void Run()
        {
            float dt = Time.DeltaTime;

            foreach (ProtoEntity e in _it)
            {
                ref PlayerWeapons playerWeapons = ref _playerAspect.PlayerWeapons.Get(e);
                ref Weapon bulletWeapon = ref _weaponAspect.Weapons.Get(playerWeapons.BulletWeapon);

                bulletWeapon.Counter += dt;

                if (bulletWeapon.Counter < bulletWeapon.ReloadTime)
                {
                    continue;
                }
                bulletWeapon.Counter -= bulletWeapon.ReloadTime;
                FireBullet(e, bulletWeapon.Prefab, bulletWeapon.SpawnDistance);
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