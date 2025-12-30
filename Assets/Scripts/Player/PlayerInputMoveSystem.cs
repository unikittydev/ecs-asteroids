using System;
using Asteroids.Input;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    public class PlayerInputMoveSystem : SystemBase
    {
        private const float EPSILON = 0.001f;

        private PlayerAspect _playerAspect;

        private IProtoIt _it;

        private IInputService _input;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _playerAspect = world.Aspect<PlayerAspect>();

            _it = world
                .Iterator()
                .Include<PlayerTag>()
                .Create();

            _input = systems.GetService<IInputService>();
            _input.Enable();
            _input.Move += OnMove;
            _input.FireStart += OnFireStart;
            _input.FireComplete += OnFireComplete;
        }

        protected override void Destroy()
        {
            _input.Move -= OnMove;
            _input.FireStart -= OnFireStart;
            _input.FireComplete -= OnFireComplete;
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

        private void OnFireStart()
        {
            foreach (ProtoEntity e in _it)
            {
                _playerAspect.IsFiring.Add(e);
            }
        }

        private void OnFireComplete()
        {
            foreach (ProtoEntity e in _it)
            {
                _playerAspect.IsFiring.Del(e);
            }
        }
    }
}
