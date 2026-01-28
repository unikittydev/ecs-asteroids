using System;

namespace Asteroids.Utils
{
    /// <summary>
    /// <inheritdoc cref="IRandomService"/>
    /// </summary>
    public class RandomService : IRandomService
    {
        private Random _rnd = new();

        public float RangeFloat(float min, float max)
        {
            double normValue = _rnd.NextDouble();
            double value = min + normValue * (max - min);

            return (float)value;
        }

        public int RangeInt(int min, int max)
        {
            return _rnd.Next(min, max);
        }

        public Vector2 UnitVector()
        {
            float angle = RangeFloat(0f, MathUtils.TAU);
            return VectorUtils.VectorFromAngle(angle);
        }
    }
}