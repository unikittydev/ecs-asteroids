namespace Asteroids.Player
{
    /// <summary>
    /// Данные о скорости игрока.
    /// </summary>
    public struct PlayerMovementSpeed
    {
        /// <summary>
        /// Скорость корабля, которой он пытается достичь при разгоне.
        /// </summary>
        public float ForwardSpeed;
        /// <summary>
        /// Вращение корабля, которого он пытается достичь при разгоне.
        /// </summary>
        public float RotationSpeed;
        /// <summary>
        /// Макс. скорость корабля.
        /// </summary>
        public float MaxForwardSpeed;
        /// <summary>
        /// Макс. вращение корабля.
        /// </summary>
        public float MaxRotationSpeed;
    }
}