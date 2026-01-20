using System;

namespace Asteroids.Input
{
    public interface IInputService
    {
        event Action<float, float> Move;

        event Action FireStart;
        event Action FireComplete;
        event Action LaserStart;
        event Action LaserComplete;

        void Enable();
        void Disable();
    }
}
