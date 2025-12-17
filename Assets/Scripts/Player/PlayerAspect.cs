using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    public class PlayerAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<PlayerInput> PlayersInput;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            PlayersInput = _world.CreateAndAddPool<PlayerInput>();
            _world.CreateAndAddPool<PlayerTag>();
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