#if UNITY_EDITOR
using UI.Achievements;
using UI.Achievements.Components;
using UI.Achievements.Controller;
using UI.Achievements.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Editor
{
    /// <summary>
    /// Wizard pour creer automatiquement le menu Succes
    /// </summary>
    public class AchievementsMenuSetupWizard : EditorWindow
    {
        #region Fields

        private AchievementsConfig config;

        #endregion

        #region Menu Item

        [MenuItem("Gueux VS Mafia/Setup/Create Achievements Menu")]
        private static void ShowWindow()
        {
            AchievementsMenuSetupWizard window = GetWindow<AchievementsMenuSetupWizard>();
            window.titleContent = new GUIContent("Achievements Menu Setup");
            window.minSize = new Vector2(400, 250);
            window.Show();
        }

        #endregion

        #region GUI

        private void OnGUI()
        {
            GUILayout.Label("Achievements Menu Setup", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.HelpBox(
                "Crée le menu Succès avec :\n" +
                "• Scroll horizontal avec 4 cartes\n" +
                "• Progress bar en haut à droite\n" +
                "• Bouton Retour en bas à droite\n" +
                "• Grayscale + cadenas pour les succès verrouillés\n" +
                "• 100% Responsive",
                MessageType.Info);
            GUILayout.Space(10);

            config = EditorGUILayout.ObjectField("Achievements Config", config, typeof(AchievementsConfig), false) as AchievementsConfig;

            GUILayout.Space(10);

            GUI.enabled = config != null;
            if (GUILayout.Button("Create Achievements Menu Scene", GUILayout.Height(40)))
            {
                CreateAchievementsMenuScene();
            }
            GUI.enabled = true;

            GUILayout.Space(10);

            if (config == null)
            {
                EditorGUILayout.HelpBox("⚠️ Assigner AchievementsConfig requis", MessageType.Warning);
            }
        }

        #endregion

        #region Scene Creation

        private void CreateAchievementsMenuScene()
        {
            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Create Canvas
            GameObject canvasGO = CreateCanvas();

            // Create Background
            CreateBackground(canvasGO.transform);

            // Create MainPanel
            GameObject mainPanelGO = CreateMainPanel(canvasGO.transform);

            // Create Title
            CreateTitle(mainPanelGO.transform);

            // Create Progress Bar
            CreateProgressBar(mainPanelGO.transform, out TMP_Text progressText, out Image progressFill);

            // Create ScrollView with cards
            GameObject scrollViewGO = CreateScrollView(mainPanelGO.transform, out Transform cardsContainer, out Scrollbar scrollbar);

            // Create 4 Achievement Cards
            AchievementCard[] cards = CreateAchievementCards(cardsContainer);

            // Create Close Button
            Button closeButton = CreateCloseButton(mainPanelGO.transform);

            // Create Controller + View
            AchievementsMenuController controller = CreateControllerAndView(
                canvasGO.transform,
                cards,
                progressText,
                progressFill,
                scrollbar,
                closeButton,
                cardsContainer
            );

            // Save scene
            string scenePath = "Assets/Scenes/AchievementsMenu.unity";
            EditorSceneManager.SaveScene(scene, scenePath);

            Debug.Log($"✅ Achievements Menu created at: {scenePath}");
            EditorUtility.DisplayDialog("Success",
                "Achievements Menu créé!\n\n" +
                "À FAIRE:\n" +
                "1. Assigner les sprites des succès dans AchievementsConfig\n" +
                "2. Créer InputActionReference pour Escape\n" +
                "3. Ajouter la scène dans Build Settings",
                "OK");

            Selection.activeGameObject = canvasGO;
        }

        #endregion

        #region Canvas

        private GameObject CreateCanvas()
        {
            GameObject canvasGO = new GameObject("AchievementsCanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100; // Above MainMenu

            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGO.AddComponent<GraphicRaycaster>();

            return canvasGO;
        }

        #endregion

        #region Background

        private void CreateBackground(Transform parent)
        {
            GameObject bgGO = new GameObject("Background");
            bgGO.transform.SetParent(parent, false);

            RectTransform rect = bgGO.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;

            Image img = bgGO.AddComponent<Image>();
            img.color = config.backgroundColor;
        }

        #endregion

        #region Main Panel

        private GameObject CreateMainPanel(Transform parent)
        {
            GameObject panelGO = new GameObject("MainPanel");
            panelGO.transform.SetParent(parent, false);

            RectTransform rect = panelGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(1600, 900);

            return panelGO;
        }

        #endregion

        #region Title

        private void CreateTitle(Transform parent)
        {
            GameObject titleGO = new GameObject("Title");
            titleGO.transform.SetParent(parent, false);

            RectTransform rect = titleGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(50, -50);
            rect.sizeDelta = new Vector2(400, 60);

            TMP_Text text = titleGO.AddComponent<TextMeshProUGUI>();
            text.text = "Succès";
            text.fontSize = 48;
            text.fontStyle = FontStyles.Bold;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Left;
        }

        #endregion

        #region Progress Bar

        private void CreateProgressBar(Transform parent, out TMP_Text progressText, out Image progressFill)
        {
            GameObject progressBarGO = new GameObject("ProgressBar");
            progressBarGO.transform.SetParent(parent, false);

            RectTransform rect = progressBarGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = config.progressBarPosition;
            rect.sizeDelta = config.progressBarSize;

            // Background
            Image bgImg = progressBarGO.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            // Fill
            GameObject fillGO = new GameObject("Fill");
            fillGO.transform.SetParent(progressBarGO.transform, false);

            RectTransform fillRect = fillGO.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;

            progressFill = fillGO.AddComponent<Image>();
            progressFill.color = config.violetPastel;
            progressFill.type = Image.Type.Filled;
            progressFill.fillMethod = Image.FillMethod.Horizontal;
            progressFill.fillAmount = 0.25f; // 1/4 par défaut

            // Text
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(progressBarGO.transform, false);

            RectTransform textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            progressText = textGO.AddComponent<TextMeshProUGUI>();
            progressText.text = "0 / 4 succès débloqués";
            progressText.fontSize = 18;
            progressText.alignment = TextAlignmentOptions.Center;
            progressText.color = Color.white;
        }

        #endregion

        #region ScrollView

        private GameObject CreateScrollView(Transform parent, out Transform cardsContainer, out Scrollbar scrollbar)
        {
            GameObject scrollViewGO = new GameObject("ScrollView");
            scrollViewGO.transform.SetParent(parent, false);

            RectTransform rect = scrollViewGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0, -50);
            rect.sizeDelta = new Vector2(-100, -300);

            ScrollRect scrollRect = scrollViewGO.AddComponent<ScrollRect>();
            scrollRect.horizontal = true;
            scrollRect.vertical = false;
            scrollRect.movementType = ScrollRect.MovementType.Elastic;

            // Viewport
            GameObject viewportGO = new GameObject("Viewport");
            viewportGO.transform.SetParent(scrollViewGO.transform, false);

            RectTransform viewportRect = viewportGO.AddComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.sizeDelta = new Vector2(0, -60); // Espace pour scrollbar
            viewportRect.anchoredPosition = new Vector2(0, 30);

            Mask mask = viewportGO.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            Image viewportImg = viewportGO.AddComponent<Image>();
            viewportImg.color = Color.clear;

            scrollRect.viewport = viewportRect;

            // Content (container des cartes)
            GameObject contentGO = new GameObject("Content");
            contentGO.transform.SetParent(viewportGO.transform, false);

            RectTransform contentRect = contentGO.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 0.5f);
            contentRect.anchorMax = new Vector2(0f, 0.5f);
            contentRect.pivot = new Vector2(0f, 0.5f);
            contentRect.anchoredPosition = Vector2.zero;

            // HorizontalLayoutGroup for cards
            HorizontalLayoutGroup layout = contentGO.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = config.cardSpacing;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            layout.padding = new RectOffset(50, 50, 0, 0);

            ContentSizeFitter fitter = contentGO.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.content = contentRect;

            // Scrollbar horizontal
            scrollbar = CreateHorizontalScrollbar(scrollViewGO.transform);
            scrollRect.horizontalScrollbar = scrollbar;

            cardsContainer = contentGO.transform;

            return scrollViewGO;
        }

        private Scrollbar CreateHorizontalScrollbar(Transform parent)
        {
            GameObject scrollbarGO = new GameObject("Scrollbar");
            scrollbarGO.transform.SetParent(parent, false);

            RectTransform rect = scrollbarGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(-200, 10);

            Image bgImg = scrollbarGO.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);

            Scrollbar scrollbar = scrollbarGO.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.LeftToRight;

            // Handle
            GameObject handleGO = new GameObject("Handle");
            handleGO.transform.SetParent(scrollbarGO.transform, false);

            RectTransform handleRect = handleGO.AddComponent<RectTransform>();
            handleRect.anchorMin = Vector2.zero;
            handleRect.anchorMax = Vector2.one;
            handleRect.sizeDelta = Vector2.zero;

            Image handleImg = handleGO.AddComponent<Image>();
            handleImg.color = config.violetPastel;

            scrollbar.handleRect = handleRect;
            scrollbar.targetGraphic = handleImg;

            return scrollbar;
        }

        #endregion

        #region Achievement Cards

        private AchievementCard[] CreateAchievementCards(Transform parent)
        {
            AchievementCard[] cards = new AchievementCard[4];

            for (int i = 0; i < 4; i++)
            {
                cards[i] = CreateAchievementCard(parent, i);
            }

            return cards;
        }

        private AchievementCard CreateAchievementCard(Transform parent, int index)
        {
            GameObject cardGO = new GameObject($"AchievementCard_{index}");
            cardGO.transform.SetParent(parent, false);

            RectTransform rect = cardGO.AddComponent<RectTransform>();
            rect.sizeDelta = config.cardSize;

            LayoutElement layoutElement = cardGO.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = config.cardSize.x;
            layoutElement.preferredHeight = config.cardSize.y;

            // Card Background
            Image cardBg = cardGO.AddComponent<Image>();
            cardBg.color = config.cardBackgroundColor;

            Outline outline = cardGO.AddComponent<Outline>();
            outline.effectColor = config.cardBorderColor;
            outline.effectDistance = new Vector2(2, -2);

            // Icon (circular)
            GameObject iconGO = new GameObject("Icon");
            iconGO.transform.SetParent(cardGO.transform, false);

            RectTransform iconRect = iconGO.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 1f);
            iconRect.anchorMax = new Vector2(0.5f, 1f);
            iconRect.pivot = new Vector2(0.5f, 1f);
            iconRect.anchoredPosition = new Vector2(0, -30);
            iconRect.sizeDelta = new Vector2(config.iconSize, config.iconSize);

            Image iconImg = iconGO.AddComponent<Image>();
            iconImg.color = Color.gray; // Placeholder

            // Circular mask
            Mask iconMask = iconGO.AddComponent<Mask>();
            iconMask.showMaskGraphic = true;

            // Create circle sprite for mask
            Texture2D circleTex = CreateCircleTexture(128);
            Sprite circleSprite = Sprite.Create(circleTex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
            iconImg.sprite = circleSprite;

            // Lock Icon
            GameObject lockGO = new GameObject("LockIcon");
            lockGO.transform.SetParent(iconGO.transform, false);

            RectTransform lockRect = lockGO.AddComponent<RectTransform>();
            lockRect.anchorMin = new Vector2(0.5f, 0.5f);
            lockRect.anchorMax = new Vector2(0.5f, 0.5f);
            lockRect.pivot = new Vector2(0.5f, 0.5f);
            lockRect.anchoredPosition = Vector2.zero;
            lockRect.sizeDelta = new Vector2(60, 60);

            Image lockImg = lockGO.AddComponent<Image>();
            lockImg.color = Color.white;
            // TODO: Assign lock icon sprite

            // Title
            GameObject titleGO = new GameObject("Title");
            titleGO.transform.SetParent(cardGO.transform, false);

            RectTransform titleRect = titleGO.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 0.5f);
            titleRect.anchorMax = new Vector2(1f, 0.5f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0, -30);
            titleRect.sizeDelta = new Vector2(-20, 40);

            TMP_Text titleText = titleGO.AddComponent<TextMeshProUGUI>();
            titleText.text = "Achievement Title";
            titleText.fontSize = 22;
            titleText.fontStyle = FontStyles.Bold;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = config.textColor;

            // Description
            GameObject descGO = new GameObject("Description");
            descGO.transform.SetParent(cardGO.transform, false);

            RectTransform descRect = descGO.AddComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0f, 0f);
            descRect.anchorMax = new Vector2(1f, 0.5f);
            descRect.pivot = new Vector2(0.5f, 1f);
            descRect.anchoredPosition = new Vector2(0, -80);
            descRect.sizeDelta = new Vector2(-20, -20);

            TMP_Text descText = descGO.AddComponent<TextMeshProUGUI>();
            descText.text = "Achievement description";
            descText.fontSize = 16;
            descText.alignment = TextAlignmentOptions.Top;
            descText.color = config.textColor;
            descText.overflowMode = TextOverflowModes.Ellipsis;

            // Add AchievementCard component
            AchievementCard card = cardGO.AddComponent<AchievementCard>();

            // Assign references via SerializedObject
            SerializedObject so = new SerializedObject(card);
            so.FindProperty("cardBackground").objectReferenceValue = cardBg;
            so.FindProperty("iconImage").objectReferenceValue = iconImg;
            so.FindProperty("lockIcon").objectReferenceValue = lockImg;
            so.FindProperty("titleText").objectReferenceValue = titleText;
            so.FindProperty("descriptionText").objectReferenceValue = descText;
            so.FindProperty("config").objectReferenceValue = config;
            so.ApplyModifiedProperties();

            return card;
        }

        #endregion

        #region Close Button

        private Button CreateCloseButton(Transform parent)
        {
            GameObject buttonGO = new GameObject("CloseButton");
            buttonGO.transform.SetParent(parent, false);

            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = new Vector2(-50, 50);
            rect.sizeDelta = new Vector2(200, 60);

            Image img = buttonGO.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            Button button = buttonGO.AddComponent<Button>();

            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            colors.highlightedColor = config.violetPastel;
            colors.pressedColor = config.violetPastel * 0.8f;
            colors.fadeDuration = 0.15f;
            button.colors = colors;

            // Text
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(buttonGO.transform, false);

            RectTransform textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            TMP_Text text = textGO.AddComponent<TextMeshProUGUI>();
            text.text = "Retour";
            text.fontSize = 24;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;

            return button;
        }

        #endregion

        #region Controller & View

        private AchievementsMenuController CreateControllerAndView(
            Transform parent,
            AchievementCard[] cards,
            TMP_Text progressText,
            Image progressFill,
            Scrollbar scrollbar,
            Button closeButton,
            Transform cardsContainer)
        {
            GameObject controllerGO = new GameObject("AchievementsMenuController");
            controllerGO.transform.SetParent(parent, false);

            AchievementsMenuController controller = controllerGO.AddComponent<AchievementsMenuController>();
            AchievementsMenuView view = controllerGO.AddComponent<AchievementsMenuView>();

            // Assign Controller
            SerializedObject controllerSO = new SerializedObject(controller);
            controllerSO.FindProperty("config").objectReferenceValue = config;
            controllerSO.ApplyModifiedProperties();

            // Assign View
            SerializedObject viewSO = new SerializedObject(view);
            viewSO.FindProperty("controller").objectReferenceValue = controller;
            viewSO.FindProperty("cardsContainer").objectReferenceValue = cardsContainer;

            SerializedProperty cardsProperty = viewSO.FindProperty("achievementCards");
            cardsProperty.arraySize = cards.Length;
            for (int i = 0; i < cards.Length; i++)
            {
                cardsProperty.GetArrayElementAtIndex(i).objectReferenceValue = cards[i];
            }

            viewSO.FindProperty("progressText").objectReferenceValue = progressText;
            viewSO.FindProperty("progressFillImage").objectReferenceValue = progressFill;
            viewSO.FindProperty("horizontalScrollbar").objectReferenceValue = scrollbar;
            viewSO.FindProperty("closeButton").objectReferenceValue = closeButton;
            viewSO.ApplyModifiedProperties();

            return controller;
        }

        #endregion

        #region Helper Methods

        private Texture2D CreateCircleTexture(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f - 2;

            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = dist < radius ? 1f : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply();
            return tex;
        }

        #endregion
    }
}
#endif