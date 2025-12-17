using System;

namespace Asteroids.Input
{
    public interface IInputService
    {
        event Action<float, float> Move;

        event Action FireStart;
        event Action FireComplete;

        void Enable();
        void Disable();
    }
}
