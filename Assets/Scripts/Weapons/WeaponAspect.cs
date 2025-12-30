using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public class WeaponAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<Weapon> Weapons;
        public ProtoPool<Bullet> Bullets;
        public ProtoPool<InitializeBulletRequest> InitializeBulletRequests;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            Weapons = _world.CreateAndAddPool<Weapon>();
            Bullets = _world.CreateAndAddPool<Bullet>();
            InitializeBulletRequests = _world.CreateAndAddPool<InitializeBulletRequest>();
        }

        public void PostInit()
        {

        }

        public ProtoWorld World()
        {
            return _world;
        }
    }
}