using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player.Unity
{
    public class PlayerConverter : Converter
    {
        protected override void Convert(in ProtoWorld world, in ProtoEntity e)
        {
            world.AddComponents<PlayerTag>(e);
        }
    }
}