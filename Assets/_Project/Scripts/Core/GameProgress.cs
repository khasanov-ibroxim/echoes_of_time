using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoesOfTime.Core
{
    /// <summary>
    /// Small versioned local save for the Chapter 1 demo.
    /// More detailed stage/object/puzzle fields can be added without losing old saves.
    /// </summary>
    public static class GameProgress
    {
        private const string VersionKey = "EOT_SaveVersion";
        private const string IntroKey = "EOT_HasSeenIntro";
        private const string LastSceneKey = "EOT_LastScene";
        private const string LastStageKey = "EOT_LastStage";
        private const int CurrentVersion = 1;

        public static bool HasSeenIntro => PlayerPrefs.GetInt(IntroKey, 0) == 1;
        public static string LastScene => PlayerPrefs.GetString(LastSceneKey, string.Empty);
        public static string LastStage => PlayerPrefs.GetString(LastStageKey, "Observatory");

        static GameProgress()
        {
            int savedVersion = PlayerPrefs.GetInt(VersionKey, 0);
            if (savedVersion > CurrentVersion)
                Debug.LogWarning("ECHOES OF TIME: save was created by a newer game version.");
            else if (savedVersion == 0)
            {
                PlayerPrefs.SetInt(VersionKey, CurrentVersion);
                PlayerPrefs.Save();
            }
        }

        public static void CompleteIntro()
        {
            PlayerPrefs.SetInt(IntroKey, 1);
            PlayerPrefs.Save();
        }

        public static void SaveScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName)) return;
            PlayerPrefs.SetString(LastSceneKey, sceneName);
            PlayerPrefs.SetString(LastStageKey, sceneName);
            PlayerPrefs.Save();
        }

        public static string GetContinueScene(string fallbackScene)
        {
            string savedScene = LastScene;
            if (!string.IsNullOrWhiteSpace(savedScene) &&
                Application.CanStreamedLevelBeLoaded(savedScene))
                return savedScene;

            return fallbackScene;
        }

        public static void ResetForNewGame()
        {
            PlayerPrefs.DeleteKey(IntroKey);
            PlayerPrefs.DeleteKey(LastSceneKey);
            PlayerPrefs.DeleteKey(LastStageKey);
            PlayerPrefs.SetInt(VersionKey, CurrentVersion);
            PlayerPrefs.Save();
        }
    }
}