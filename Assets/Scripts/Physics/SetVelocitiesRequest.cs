using Asteroids.Utils;

namespace Asteroids.Physics
{
    /// <summary>
    /// Запрос на установку скоростей при создании префаба.
    /// </summary>
    public struct SetVelocitiesRequest
    {
        public Vector2 InitialVelocity;
        public float InitialTorque;
    }
}