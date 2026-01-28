namespace Asteroids.Weapons
{
    /// <summary>
    /// Лазер.
    /// </summary>
    public struct Laser
    {
        /// <summary>
        /// Урон.
        /// </summary>
        public int Damage;
        /// <summary>
        /// Длительность стрельбы.
        /// </summary>
        public float Lifetime;
        /// <summary>
        /// Счётчик стрельбы.
        /// </summary>
        public float Counter;
    }
}