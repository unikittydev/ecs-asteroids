using UnityEngine;

namespace Asteroids.Conversion.Unity
{
    public sealed class GameObjectConverter : MonoBehaviour
    {
        public void Cleanup()
        {
            Destroy(this);
        }
    }
}