
namespace Asteroids.Time
{
    public interface ITimeService
    {
        public float DeltaTime { get; }
        public float Time { get; }

        public float FixedDeltaTime { get; }
        public float FixedTime { get; }
    }
}
