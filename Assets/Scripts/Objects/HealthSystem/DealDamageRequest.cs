using Leopotam.EcsProto;

namespace Asteroids.Objects.HealthSystem
{
    /// <summary>
    /// Запрос на нанесение урона.
    /// </summary>
    public struct DealDamageRequest
    {
        /// <summary>
        /// Кто нанёс урон.
        /// </summary>
        public ProtoEntity Source;
        /// <summary>
        /// Кому нанесли урон.
        /// </summary>
        public ProtoEntity Target;
        /// <summary>
        /// Кол-во урона.
        /// </summary>
        public int Damage;
        /// <summary>
        /// Время неуязвимости после нанесения урона.
        /// </summary>
        public float? InvincibilityDuration;
    }
}