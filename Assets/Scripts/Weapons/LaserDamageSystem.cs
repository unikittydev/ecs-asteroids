using Asteroids.Physics;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Weapons
{
    public class LaserDamageSystem : SystemBase
    {
        private IProtoIt _it = ProtoIterator
            .Include<Laser, CollisionBeginEvent>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                Logger.Warn("!! " + e);
            }
        }
    }
}