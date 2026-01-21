namespace Asteroids.Utils
{
    public interface IRandomService
    {
        float RangeFloat(float min, float max);
        int RangeInt(int min, int max);
        Vector2 UnitVector();
    }
}