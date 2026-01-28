namespace Asteroids
{
    /// <summary>
    /// Сервис замера производительности через профайлер.
    /// </summary>
    public interface IProfilerService
    {
        void BeginSample(string name);

        void EndSample(string name);
    }
}
