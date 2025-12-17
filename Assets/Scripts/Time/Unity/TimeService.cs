
namespace Asteroids.Time.Unity
{
    public class TimeService : ITimeService
    {
        public float DeltaTime => UnityEngine.Time.deltaTime;
        public float Time => UnityEngine.Time.time;

        public float FixedDeltaTime => UnityEngine.Time.fixedDeltaTime;
        public float FixedTime => UnityEngine.Time.fixedTime;
    }
}