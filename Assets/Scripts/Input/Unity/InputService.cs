using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Asteroids.Input.Unity
{
    public class InputService : IInputService
    {
        private InputSystem_Actions _input = new();

        public event Action<float, float> Move;

        public event Action FireStart;
        public event Action FireComplete;

        public void Enable()
        {
            _input.Enable();

            _input.Player.Move.performed += OnMovePerform;
            _input.Player.Attack.started += OnFireStart;
            _input.Player.Attack.canceled += OnFireComplete;
        }

        public void Disable()
        {
            _input.Disable();

            _input.Player.Move.performed -= OnMovePerform;
            _input.Player.Attack.started -= OnFireStart;
            _input.Player.Attack.canceled -= OnFireComplete;
        }

        private void OnMovePerform(InputAction.CallbackContext ctx)
        {
            Vector2 value = ctx.ReadValue<Vector2>();
            Move?.Invoke(value.x, value.y);
        }

        private void OnFireStart(InputAction.CallbackContext _)
        {
            FireStart?.Invoke();
        }

        private void OnFireComplete(InputAction.CallbackContext _)
        {
            FireComplete?.Invoke();
        }
    }
}
