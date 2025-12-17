using Asteroids.Time;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    public class PlayerMovementSystem : IProtoInitSystem, IProtoRunSystem
    {
        private PlayerAspect _playerAspect;
        private TransformAspect _transformAspect;

        private ProtoIt _it;

        private ITimeService _time;

        public void Init(IProtoSystems systems)
        {
            _playerAspect = systems.World().Aspect<PlayerAspect>();
            _transformAspect = systems.World().Aspect<TransformAspect>();

            _it = new ProtoIt(new[] { typeof(PlayerTag), typeof(PlayerInput) });
            _it.Init(systems.World());

            _time = systems.GetService<ITimeService>();
        }

        public void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                float dt = _time.DeltaTime;

                ref PlayerInput input = ref _playerAspect.PlayersInput.Get(e);

                _transformAspect.Positions.Get(e).X += input.Movement * dt * 10;
                _transformAspect.Rotations.Get(e).Angle += input.Rotate * dt * 60;
            }
        }
    }
}