using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Asteroids.Input.Unity
{
    /// <summary>
    /// <inheritdoc cref="IInputService"/>
    /// </summary>
    public class InputService : IInputService
    {
        private InputSystem_Actions _input = new();

        public event Action<float, float> Move;

        public event Action FireStart;
        public event Action FireComplete;
        public event Action LaserStart;
        public event Action LaserComplete;

        public void Enable()
        {
            _input.Enable();

            _input.Player.Move.performed += OnMovePerform;
            _input.Player.Attack.started += OnFireStart;
            _input.Player.Attack.canceled += OnFireComplete;
            _input.Player.Jump.started += OnLaserStart;
            _input.Player.Jump.canceled += OnLaserComplete;
        }

        public void Disable()
        {
            _input.Disable();

            _input.Player.Move.performed -= OnMovePerform;
            _input.Player.Attack.started -= OnFireStart;
            _input.Player.Attack.canceled -= OnFireComplete;
            _input.Player.Jump.started -= OnLaserStart;
            _input.Player.Jump.canceled -= OnLaserComplete;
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

        private void OnLaserStart(InputAction.CallbackContext _)
        {
            LaserStart?.Invoke();
        }

        private void OnLaserComplete(InputAction.CallbackContext _)
        {
            LaserComplete?.Invoke();
        }
    }
}
