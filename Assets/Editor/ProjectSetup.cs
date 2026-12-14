using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEditor.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EchoesOfTime.EditorTools
{
    public static class ProjectSetup
    {
        private const string BootPath = "Assets/_Project/Scenes/Boot.unity";
        private const string ObservatoryPath = "Assets/_Project/Scenes/Observatory.unity";
        private static readonly Color Ink = new Color32(12, 20, 32, 255);
        private static readonly Color Panel = new Color32(22, 34, 48, 245);
        private static readonly Color Gold = new Color32(218, 180, 112, 255);
        private static readonly Color Cream = new Color32(241, 233, 216, 255);

        [MenuItem("ECHOES OF TIME/Setup Main Menu + Observatory")]
        public static void SetupProject()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var boot = EditorSceneManager.OpenScene(BootPath, OpenSceneMode.Single);
            BuildMainMenu(boot);
            EditorSceneManager.SaveScene(boot, BootPath);

            var observatory = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildObservatory();
            EditorSceneManager.SaveScene(observatory, ObservatoryPath);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootPath, true),
                new EditorBuildSettingsScene(ObservatoryPath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(BootPath, OpenSceneMode.Single);
            Debug.Log("ECHOES OF TIME: Main Menu and Observatory placeholder are ready. Both scenes were added to Build Settings.");
            EditorUtility.DisplayDialog("ECHOES OF TIME", "Main Menu and Observatory placeholder created. Press Play to test the menu.", "OK");
        }

        private static void BuildMainMenu(Scene scene)
        {
            var canvas = FindInScene<Canvas>(scene);
            if (canvas == null)
            {
                Debug.LogError("Boot scene does not contain a Canvas. Setup stopped.");
                return;
            }

            var scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var panel = FindChild(canvas.transform, "MainMenuPanel");
            if (panel == null)
            {
                Debug.LogError("BootCanvas/MainMenuPanel was not found. Setup stopped.");
                return;
            }

            var panelRect = panel.GetComponent<RectTransform>();
            Stretch(panelRect);
            var panelImage = panel.GetComponent<Image>();
            if (panelImage == null) panelImage = panel.gameObject.AddComponent<Image>();
            panelImage.color = Ink;

            var existingPlay = FindInChildren<Button>(panel.transform, "PlayButton");
            if (existingPlay == null)
                existingPlay = CreateButton(panel.transform, "PlayButton", "PLAY", new Vector2(0, -100), new Vector2(420, 82));

            PositionButton(existingPlay, new Vector2(0, -100), new Vector2(420, 82));
            StyleButton(existingPlay, Gold, Ink);

            CreateOrUpdateText(panel.transform, "GameTitle", "ECHOES OF TIME", new Vector2(0, 230), new Vector2(1100, 150), 76, Gold, FontStyles.Bold);
            CreateOrUpdateText(panel.transform, "Tagline", "EVERY OBJECT REMEMBERS", new Vector2(0, 145), new Vector2(1000, 60), 25, Cream, FontStyles.Normal);

            var settings = CreateButton(panel.transform, "SettingsButton", "SETTINGS", new Vector2(0, -205), new Vector2(420, 70));
            StyleButton(settings, Panel, Cream);
            var quit = CreateButton(panel.transform, "QuitButton", "QUIT", new Vector2(0, -295), new Vector2(420, 70));
            StyleButton(quit, Panel, Cream);

            var settingsPanel = FindChild(canvas.transform, "SettingsPanel");
            if (settingsPanel == null)
                settingsPanel = CreateRect("SettingsPanel", canvas.transform);
            Stretch(settingsPanel.GetComponent<RectTransform>());
            var settingsImage = settingsPanel.GetComponent<Image>();
            if (settingsImage == null) settingsImage = settingsPanel.gameObject.AddComponent<Image>();
            settingsImage.color = new Color32(8, 14, 24, 248);
            CreateOrUpdateText(settingsPanel, "SettingsTitle", "SETTINGS", new Vector2(0, 170), new Vector2(800, 100), 58, Gold, FontStyles.Bold);
            CreateOrUpdateText(settingsPanel, "SettingsNote", "Language and audio options will be added here.", new Vector2(0, 35), new Vector2(1000, 80), 27, Cream, FontStyles.Normal);
            var close = CreateButton(settingsPanel, "CloseSettingsButton", "BACK", new Vector2(0, -130), new Vector2(360, 72));
            StyleButton(close, Gold, Ink);
            settingsPanel.gameObject.SetActive(false);

            var controller = panel.GetComponent<EchoesOfTime.UI.MainMenuController>();
            if (controller == null) controller = panel.gameObject.AddComponent<EchoesOfTime.UI.MainMenuController>();
            var serialized = new SerializedObject(controller);
            serialized.FindProperty("playButton").objectReferenceValue = existingPlay;
            serialized.FindProperty("settingsButton").objectReferenceValue = settings;
            serialized.FindProperty("quitButton").objectReferenceValue = quit;
            serialized.FindProperty("settingsPanel").objectReferenceValue = settingsPanel.gameObject;
            serialized.FindProperty("closeSettingsButton").objectReferenceValue = close;
            serialized.FindProperty("firstLevelSceneName").stringValue = "Observatory";
            serialized.ApplyModifiedPropertiesWithoutUndo();

            if (FindInScene<EventSystem>(scene) == null)
            {
                var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
                Undo.RegisterCreatedObjectUndo(eventSystem, "Create EventSystem");
            }
        }

        private static void BuildObservatory()
        {
            var cameraObject = new GameObject("Main Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Ink;
            cameraObject.tag = "MainCamera";

            var canvasObject = new GameObject("ObservatoryCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var background = CreateRect("Background", canvas.transform);
            Stretch(background.GetComponent<RectTransform>());
            var image = background.gameObject.AddComponent<Image>();
            image.color = Ink;

            CreateOrUpdateText(background, "ChapterLabel", "CHAPTER 01  /  THE LOST LETTER", new Vector2(0, 180), new Vector2(1400, 100), 34, Gold, FontStyles.Bold);
            CreateOrUpdateText(background, "SceneTitle", "THE OBSERVATORY", new Vector2(0, 40), new Vector2(1400, 150), 76, Cream, FontStyles.Bold);
            CreateOrUpdateText(background, "ComingSoon", "The first hidden-object scene is under construction.", new Vector2(0, -65), new Vector2(1200, 80), 28, Cream, FontStyles.Normal);
            var back = CreateButton(background, "BackToMenuButton", "BACK TO MENU", new Vector2(0, -190), new Vector2(420, 78));
            StyleButton(back, Gold, Ink);
            var navigation = background.gameObject.AddComponent<EchoesOfTime.Core.SceneNavigation>();
            UnityEventTools.AddPersistentListener(back.onClick, navigation.BackToMenu);

            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        private static T FindInScene<T>(Scene scene) where T : Component
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var found = root.GetComponentInChildren<T>(true);
                if (found != null) return found;
            }
            return null;
        }

        private static T FindInChildren<T>(Transform root, string objectName) where T : Component
        {
            var child = FindChild(root, objectName);
            return child == null ? null : child.GetComponent<T>();
        }

        private static Transform FindChild(Transform root, string objectName)
        {
            foreach (Transform child in root)
            {
                if (child.name == objectName) return child;
                var nested = FindChild(child, objectName);
                if (nested != null) return nested;
            }
            return null;
        }

        private static RectTransform CreateRect(string objectName, Transform parent)
        {
            var go = new GameObject(objectName, typeof(RectTransform));
            go.layer = 5;
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
        }

        private static Button CreateButton(Transform parent, string objectName, string label, Vector2 position, Vector2 size)
        {
            var rect = CreateRect(objectName, parent);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var image = rect.gameObject.AddComponent<Image>();
            image.color = Gold;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            var textRect = CreateRect("Label", rect);
            Stretch(textRect);
            var text = textRect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = label;
            text.font = TMP_Settings.defaultFontAsset;
            text.fontSize = 27;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Ink;
            text.raycastTarget = false;
            return button;
        }

        private static void PositionButton(Button button, Vector2 position, Vector2 size)
        {
            var rect = button.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void StyleButton(Button button, Color background, Color foreground)
        {
            var image = button.GetComponent<Image>();
            image.color = background;
            var text = button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (text != null) text.color = foreground;
            var colors = button.colors;
            colors.normalColor = background;
            colors.highlightedColor = new Color(
                Mathf.Clamp01(background.r + 0.12f),
                Mathf.Clamp01(background.g + 0.12f),
                Mathf.Clamp01(background.b + 0.12f), background.a);
            colors.pressedColor = new Color(background.r * 0.8f, background.g * 0.8f, background.b * 0.8f, background.a);
            button.colors = colors;
        }

        private static void CreateOrUpdateText(Transform parent, string objectName, string value, Vector2 position,
            Vector2 size, float fontSize, Color color, FontStyles style)
        {
            var existing = FindChild(parent, objectName);
            var rect = existing == null ? CreateRect(objectName, parent) : existing.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var text = rect.GetComponent<TextMeshProUGUI>();
            if (text == null) text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.font = TMP_Settings.defaultFontAsset;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = TextAlignmentOptions.Center;
            text.color = color;
            text.raycastTarget = false;
        }
    }
}
