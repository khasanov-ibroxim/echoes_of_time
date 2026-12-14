using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EchoesOfTime.UI
{
    /// <summary>
    /// Connects the main menu buttons to the first chapter and settings panel.
    /// Add this component to MainMenuPanel and assign the references in the Inspector.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Main menu buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("Settings panel (optional)")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Button closeSettingsButton;

        [Header("Scene")]
        [SerializeField] private string firstLevelSceneName = "Observatory";

        private void Awake()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(false);

            if (playButton != null)
                playButton.onClick.AddListener(Play);

            if (settingsButton != null)
                settingsButton.onClick.AddListener(OpenSettings);

            if (quitButton != null)
                quitButton.onClick.AddListener(Quit);

            if (closeSettingsButton != null)
                closeSettingsButton.onClick.AddListener(CloseSettings);
        }

        private void OnDestroy()
        {
            if (playButton != null)
                playButton.onClick.RemoveListener(Play);

            if (settingsButton != null)
                settingsButton.onClick.RemoveListener(OpenSettings);

            if (quitButton != null)
                quitButton.onClick.RemoveListener(Quit);

            if (closeSettingsButton != null)
                closeSettingsButton.onClick.RemoveListener(CloseSettings);
        }

        public void Play()
        {
            if (string.IsNullOrWhiteSpace(firstLevelSceneName) ||
                !Application.CanStreamedLevelBeLoaded(firstLevelSceneName))
            {
                Debug.LogWarning(
                    $"ECHOES OF TIME: scene '{firstLevelSceneName}' is not in Build Profiles. " +
                    "Create the Observatory scene and add it to the active build profile."
                );
                return;
            }

            SceneManager.LoadScene(firstLevelSceneName);
        }

        public void OpenSettings()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(true);
        }

        public void CloseSettings()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(false);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            Debug.Log("ECHOES OF TIME: Quit requested (Editor play mode is not closed automatically).");
#else
            Application.Quit();
#endif
        }
    }
}
