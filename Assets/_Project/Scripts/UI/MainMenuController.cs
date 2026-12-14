using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using EchoesOfTime.Core;

namespace EchoesOfTime.UI
{
    /// <summary>
    /// Main menu flow: first launch shows the story intro; later launches continue
    /// from the last saved scene. Intro UI is built at runtime, so no scene wiring is required.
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

        private GameObject introRoot;
        private Text introBody;
        private Text introNextLabel;
        private Button introNextButton;
        private int introPage;

        private readonly string[] introEnglish =
        {
            "Years ago, Elara's parents vanished without a trace. The only things they left behind were an old clock and a handful of strange notes.",
            "Her younger brother Noah loved history and forgotten objects. One night, he entered the abandoned observatory to repair the clock. He never came home.",
            "Elara finds Noah's letter inside the observatory. He is alive — but trapped in the year 1897. A mysterious presence called the Angel is watching. Elara must follow the clues and find a way to reach him."
        };

        private readonly string[] introRussian =
        {
            "Несколько лет назад родители Элары бесследно исчезли. После них остались лишь старые часы и несколько загадочных записок.",
            "Младший брат Элары, Ноа, любил историю и старинные вещи. Однажды ночью он отправился в заброшенную обсерваторию, чтобы починить часы, и не вернулся.",
            "В обсерватории Элара находит письмо Ноа. Он жив — но оказался в 1897 году. За ним наблюдает таинственное существо по имени Ангел. Эларе предстоит разгадать подсказки и найти путь к брату."
        };

        private bool UseRussian => Application.systemLanguage == SystemLanguage.Russian;

        private void Awake()
        {
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (playButton != null) playButton.onClick.AddListener(Play);
            if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
            if (quitButton != null) quitButton.onClick.AddListener(Quit);
            if (closeSettingsButton != null) closeSettingsButton.onClick.AddListener(CloseSettings);

            TMP_Text playLabel = playButton != null ? playButton.GetComponentInChildren<TMP_Text>() : null;
            if (playLabel != null)
                playLabel.text = GameProgress.HasSeenIntro ? "CONTINUE" : "PLAY";
        }

        private void OnDestroy()
        {
            if (playButton != null) playButton.onClick.RemoveListener(Play);
            if (settingsButton != null) settingsButton.onClick.RemoveListener(OpenSettings);
            if (quitButton != null) quitButton.onClick.RemoveListener(Quit);
            if (closeSettingsButton != null) closeSettingsButton.onClick.RemoveListener(CloseSettings);
        }

        public void Play()
        {
            if (!CanLoad(firstLevelSceneName)) return;

            if (!GameProgress.HasSeenIntro)
            {
                ShowIntro();
                return;
            }

            LoadSavedGame();
        }

        private void LoadSavedGame()
        {
            string scene = GameProgress.GetContinueScene(firstLevelSceneName);
            if (!CanLoad(scene)) return;
            GameProgress.SaveScene(scene);
            SceneManager.LoadScene(scene);
        }

        private bool CanLoad(string sceneName)
        {
            if (!string.IsNullOrWhiteSpace(sceneName) && Application.CanStreamedLevelBeLoaded(sceneName))
                return true;

            Debug.LogWarning($"ECHOES OF TIME: scene '{sceneName}' is not in Build Profiles.");
            return false;
        }

        private void ShowIntro()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null) canvas = FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("ECHOES OF TIME: Intro requires a Canvas in the Boot scene.");
                return;
            }

            introRoot = new GameObject("StoryIntroOverlay", typeof(RectTransform), typeof(Image));
            introRoot.transform.SetParent(canvas.transform, false);
            RectTransform rootRect = introRoot.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;
            introRoot.GetComponent<Image>().color = new Color(0.015f, 0.025f, 0.045f, 0.98f);

            CreateText(introRoot.transform, "STORY", 42, new Vector2(0.5f, 0.78f), new Vector2(1200, 90), new Color(0.86f, 0.70f, 0.44f), FontStyle.Bold);
            introBody = CreateText(introRoot.transform, string.Empty, 30, new Vector2(0.5f, 0.50f), new Vector2(1250, 300), Color.white, FontStyle.Normal);
            introBody.alignment = TextAnchor.MiddleCenter;

            introNextButton = CreateButton(introRoot.transform, new Vector2(0.5f, 0.19f), new Vector2(360, 76));
            introNextButton.onClick.AddListener(NextIntroPage);
            introNextLabel = CreateText(introNextButton.transform, "NEXT", 24, new Vector2(0.5f, 0.5f), new Vector2(340, 70), new Color(0.08f, 0.06f, 0.03f), FontStyle.Bold);
            introNextLabel.alignment = TextAnchor.MiddleCenter;

            introPage = 0;
            RefreshIntroPage();
        }

        private Text CreateText(Transform parent, string value, int size, Vector2 anchor, Vector2 dimensions, Color color, FontStyle style)
        {
            GameObject go = new GameObject("StoryText", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = dimensions;
            Text text = go.GetComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private Button CreateButton(Transform parent, Vector2 anchor, Vector2 dimensions)
        {
            GameObject go = new GameObject("ContinueIntroButton", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = dimensions;
            go.GetComponent<Image>().color = new Color(0.72f, 0.48f, 0.19f);
            return go.GetComponent<Button>();
        }

        private void RefreshIntroPage()
        {
            string[] pages = UseRussian ? introRussian : introEnglish;
            introBody.text = pages[introPage];
            introNextLabel.text = introPage == pages.Length - 1
                ? (UseRussian ? "НАЧАТЬ" : "BEGIN")
                : (UseRussian ? "ДАЛЕЕ" : "NEXT");
        }

        private void NextIntroPage()
        {
            string[] pages = UseRussian ? introRussian : introEnglish;
            introPage++;
            if (introPage < pages.Length)
            {
                RefreshIntroPage();
                return;
            }

            GameProgress.CompleteIntro();
            GameProgress.SaveScene(firstLevelSceneName);
            SceneManager.LoadScene(firstLevelSceneName);
        }

        public void OpenSettings()
        {
            if (settingsPanel != null) settingsPanel.SetActive(true);
        }

        public void CloseSettings()
        {
            if (settingsPanel != null) settingsPanel.SetActive(false);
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