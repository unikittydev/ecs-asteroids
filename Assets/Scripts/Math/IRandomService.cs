namespace Asteroids.Utils
{
    /// <summary>
    /// Сервис для вычисления случайных чисел.
    /// </summary>
    public interface IRandomService
    {
        /// <summary>
        /// Случайный float в диапазоне [min, max).
        /// </summary>
        float RangeFloat(float min, float max);
        /// <summary>
        /// Случайный int в диапазоне [min, max).
        /// </summary>
        int RangeInt(int min, int max);
        /// <summary>
        /// Случайный единичный вектор.
        /// </summary>
        Vector2 UnitVector();
    }
}