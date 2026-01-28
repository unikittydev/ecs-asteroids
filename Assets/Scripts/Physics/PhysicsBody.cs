namespace Asteroids.Physics
{
    /// <summary>
    /// Физическое тело.
    /// </summary>
    public struct PhysicsBody
    {
        /// <summary>
        /// Масса.
        /// </summary>
        public float Mass;
        /// <summary>
        /// Прыгучесть. Нужна для рассчёта скорости при столкновении.
        /// </summary>
        public float Bounciness;
    }
}