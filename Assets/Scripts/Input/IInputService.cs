using System;

namespace Asteroids.Input
{
    /// <summary>
    /// Сервис для передачи событий о вводе системам.
    /// </summary>
    public interface IInputService
    {
        /// <summary>
        /// Событие ввода. В параметры передаётся ввод по горизонтальной оси и по вертикальной.
        /// </summary>
        event Action<float, float> Move;

        /// <summary>
        /// Событие начала стрельбы пулями.
        /// </summary>
        event Action FireStart;
        /// <summary>
        /// Событие завершения стрельбы пулями.
        /// </summary>
        event Action FireComplete;
        /// <summary>
        /// Событие начала стрельбы лазером.
        /// </summary>
        event Action LaserStart;
        /// <summary>
        /// Событие завершения стрельбы лазером.
        /// </summary>
        event Action LaserComplete;
        /// <summary>
        /// Включить ввод.
        /// </summary>
        void Enable();
        /// <summary>
        /// Выключить ввод.
        /// </summary>
        void Disable();
    }
}
