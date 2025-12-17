using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Transform
{

    public class TransformAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<Position> Positions;
        public ProtoPool<Rotation> Rotations;

        public void Init(ProtoWorld world)
        {
            _world = world;
            world.AddAspect(this);

            Positions = world.CreateAndAddPool<Position>();
            Rotations = world.CreateAndAddPool<Rotation>();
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