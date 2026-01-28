namespace Asteroids.Player
{
    /// <summary>
    /// Ввод игрока.
    /// </summary>
    public struct PlayerInput
    {
        /// <summary>
        /// Ввод "вперёд-назад" в диапазоне [-1, 1].
        /// </summary>
        public float Forward;
        /// <summary>
        /// Ввод "влево-вправо" в диапазоне [-1, 1].
        /// </summary>
        public float Rotation;
    }
}