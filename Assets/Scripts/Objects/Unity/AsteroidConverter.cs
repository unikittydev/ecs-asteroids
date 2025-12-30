using Asteroids.Conversion.Unity;
using Asteroids.Portal;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects.Unity
{
    public class AsteroidConverter : Converter
    {
        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents<AsteroidTag, TeleportableTag>(e);
        }
    }
}