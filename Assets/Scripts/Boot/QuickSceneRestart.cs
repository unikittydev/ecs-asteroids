using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Asteroids.Boot
{
    [RequireComponent(typeof(Button))]
    public class QuickSceneRestart : MonoBehaviour
    {
        private void OnEnable()
        {
            GetComponent<Button>().onClick.AddListener(RestartScene);
        }

        private void OnDisable()
        {
            GetComponent<Button>().onClick.RemoveAllListeners();
        }

        private void RestartScene()
        {
            SceneManager.LoadScene(0);
        }
    }
}
