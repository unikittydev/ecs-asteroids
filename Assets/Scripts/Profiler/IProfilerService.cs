namespace Asteroids
{
    public interface IProfilerService
    {
        void BeginSample(string name);

        void EndSample(string name);
    }
}
