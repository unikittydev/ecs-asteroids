using System;
using Asteroids.Input;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    public class PlayerInputMoveSystem : IProtoInitSystem, IProtoDestroySystem
    {
        private const float EPSILON = 0.001f;

        private PlayerAspect _playerAspect;

        private ProtoIt _it;

        private IInputService _input;

        public void Init(IProtoSystems systems)
        {
            _playerAspect = systems.World().Aspect<PlayerAspect>();

            _it = new ProtoIt(new[] { typeof(PlayerTag) });
            _it.Init(systems.World());

            _input = systems.GetService<IInputService>();
            _input.Enable();
            _input.Move += OnMove;
        }

        public void Destroy()
        {
            _input.Move -= OnMove;
            _input.Disable();
        }

        private void OnMove(float rotate, float move)
        {
            foreach (ProtoEntity e in _it)
            {
                if (_playerAspect.PlayersInput.Has(e))
                {
                    if (MathF.Abs(rotate) < EPSILON && MathF.Abs(move) < EPSILON)
                    {
                        _playerAspect.PlayersInput.Del(e);
                        continue;
                    }
                }
                else
                {
                    _playerAspect.PlayersInput.Add(e);
                }

                ref PlayerInput input = ref _playerAspect.PlayersInput.Get(e);
                input.Rotation = -rotate;
                input.Forward = move;
            }
        }
    }
}
