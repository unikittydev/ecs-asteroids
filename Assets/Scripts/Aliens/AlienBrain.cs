namespace Asteroids.Aliens
{
    /// <summary>
    /// Мозг летающей тарелки.
    /// </summary>
    public struct AlienBrain
    {
        /// <summary>
        /// Радиус обнаружения препятствия.
        /// </summary>
        public float Radius;
        /// <summary>
        /// Вес поведения избегания.
        /// </summary>
        public float AvoidWeight;
        /// <summary>
        /// Весь поведения погони за игроком.
        /// </summary>
        public float ChaseWeight;
    }
}