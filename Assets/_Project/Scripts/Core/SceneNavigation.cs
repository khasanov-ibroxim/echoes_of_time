using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoesOfTime.Core
{
    public sealed class SceneNavigation : MonoBehaviour
    {
        public void Load(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning($"Scene '{sceneName}' is not included in the active Build Profile.");
                return;
            }

            SceneManager.LoadScene(sceneName);
        }

        public void BackToMenu()
        {
            Load("Boot");
        }
    }
}
