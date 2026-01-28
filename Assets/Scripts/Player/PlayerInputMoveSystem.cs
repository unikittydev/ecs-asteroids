using System;
using Asteroids.Input;
using Asteroids.Objects.HealthSystem;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Player
{
    /// <summary>
    /// Система ввода игрока. Перехватывает события ввода и меняет компонент ввода.
    /// </summary>
    public class PlayerInputMoveSystem : SystemBase
    {
        private const float EPSILON = 0.001f;

        [GetAspect] private PlayerAspect _playerAspect;

        private IProtoIt _it = ProtoIterator
            .Include<PlayerTag>()
            .Exclude<IsDeadTag>()
            .Create();

        private IInputService _input;

        protected override void Init(IProtoSystems systems)
        {
            _input = systems.GetService<IInputService>();
            _input.Enable();
            _input.Move += OnMove;
            _input.FireStart += OnFireStart;
            _input.FireComplete += OnFireComplete;
            _input.LaserStart += OnLaserStart;
            _input.LaserComplete += OnLaserComplete;
        }

        protected override void Destroy()
        {
            _input.Move -= OnMove;
            _input.FireStart -= OnFireStart;
            _input.FireComplete -= OnFireComplete;
            _input.LaserStart -= OnLaserStart;
            _input.LaserComplete -= OnLaserComplete;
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
                _playerAspect.IsFiringMain.Add(e);
            }
        }

        private void OnFireComplete()
        {
            foreach (ProtoEntity e in _it)
            {
                _playerAspect.IsFiringMain.Del(e);
            }
        }

        private void OnLaserStart()
        {
            foreach (ProtoEntity e in _it)
            {
                _playerAspect.IsFiringAbility.Add(e);
            }
        }

        private void OnLaserComplete()
        {
            foreach (ProtoEntity e in _it)
            {
                _playerAspect.IsFiringAbility.Del(e);
            }
        }
    }
}
