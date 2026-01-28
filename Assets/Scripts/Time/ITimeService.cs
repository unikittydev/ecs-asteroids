
namespace Asteroids.Time
{
    /// <summary>
    /// Сервис информации об игровом времени.
    /// </summary>
    public interface ITimeService
    {
        public float DeltaTime { get; }
        public float Time { get; }

        public float FixedDeltaTime { get; }
        public float FixedTime { get; }
    }
}
