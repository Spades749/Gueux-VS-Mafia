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
    /// Wizard avec ScrollView horizontal et scrollbar custom
    /// </summary>
    public class SimpleAchievementsWizard : EditorWindow
    {
        #region Fields
        
        private AchievementsConfig config;
        
        #endregion

        #region Menu Item
        
        [MenuItem("Gueux VS Mafia/Setup/Create Achievements Menu (SIMPLE)")]
        private static void ShowWindow()
        {
            SimpleAchievementsWizard window = GetWindow<SimpleAchievementsWizard>();
            window.titleContent = new GUIContent("Simple Achievements");
            window.minSize = new Vector2(400, 200);
            window.Show();
        }
        
        #endregion

        #region GUI
        
        private void OnGUI()
        {
            GUILayout.Label("Achievements Menu - Version SIMPLE", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            EditorGUILayout.HelpBox(
                "WIZARD SIMPLE ET FONCTIONNEL\n\n" +
                "Cree :\n" +
                "- Canvas responsive\n" +
                "- 4 cartes VISIBLES avec cercles rognes\n" +
                "- Scroll horizontal avec scrollbar custom\n" +
                "- Overlay noir + gros cadenas sur verrouillee\n" +
                "- Progress bar\n" +
                "- Bouton Retour", 
                MessageType.Info);
            
            GUILayout.Space(10);
            
            config = EditorGUILayout.ObjectField("Config", config, typeof(AchievementsConfig), false) as AchievementsConfig;
            
            GUILayout.Space(10);
            
            GUI.enabled = config != null;
            if (GUILayout.Button("CREER LA SCENE", GUILayout.Height(50)))
            {
                CreateScene();
            }
            GUI.enabled = true;
        }
        
        #endregion

        #region Scene Creation
        
        private void CreateScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            
            // 1. Canvas
            GameObject canvasGO = new GameObject("AchievementsCanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasGO.AddComponent<GraphicRaycaster>();
            
            // 2. Background
            GameObject bgGO = new GameObject("Background");
            bgGO.transform.SetParent(canvasGO.transform, false);
            RectTransform bgRect = bgGO.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            Image bgImg = bgGO.AddComponent<Image>();
            bgImg.color = config.backgroundColor;
            
            // 3. Titre
            GameObject titleGO = new GameObject("Title");
            titleGO.transform.SetParent(canvasGO.transform, false);
            RectTransform titleRect = titleGO.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 1);
            titleRect.anchorMax = new Vector2(0, 1);
            titleRect.pivot = new Vector2(0, 1);
            titleRect.anchoredPosition = new Vector2(50, -50);
            titleRect.sizeDelta = new Vector2(400, 60);
            TMP_Text titleText = titleGO.AddComponent<TextMeshProUGUI>();
            titleText.text = "Succès";
            titleText.fontSize = 48;
            titleText.fontStyle = FontStyles.Bold;
            titleText.color = Color.white;
            
            // 4. Progress Bar
            GameObject progressGO = new GameObject("ProgressBar");
            progressGO.transform.SetParent(canvasGO.transform, false);
            RectTransform progressRect = progressGO.AddComponent<RectTransform>();
            progressRect.anchorMin = new Vector2(1, 1);
            progressRect.anchorMax = new Vector2(1, 1);
            progressRect.pivot = new Vector2(1, 1);
            progressRect.anchoredPosition = new Vector2(-50, -50);
            progressRect.sizeDelta = new Vector2(250, 40);
            Image progressBg = progressGO.AddComponent<Image>();
            progressBg.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            
            GameObject fillGO = new GameObject("Fill");
            fillGO.transform.SetParent(progressGO.transform, false);
            RectTransform fillRect = fillGO.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            Image fillImg = fillGO.AddComponent<Image>();
            fillImg.color = config.violetPastel;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillAmount = 0.25f;
            
            GameObject progressTextGO = new GameObject("Text");
            progressTextGO.transform.SetParent(progressGO.transform, false);
            RectTransform progressTextRect = progressTextGO.AddComponent<RectTransform>();
            progressTextRect.anchorMin = Vector2.zero;
            progressTextRect.anchorMax = Vector2.one;
            progressTextRect.sizeDelta = Vector2.zero;
            TMP_Text progressText = progressTextGO.AddComponent<TextMeshProUGUI>();
            progressText.text = "0 / 4 succès débloqués";
            progressText.fontSize = 18;
            progressText.alignment = TextAlignmentOptions.Center;
            progressText.color = Color.white;
            
            // 5. ScrollView avec scrollbar custom
            Scrollbar scrollbar;
            Transform cardsContainer;
            GameObject scrollViewGO = CreateScrollView(canvasGO.transform, out cardsContainer, out scrollbar);
            
            // 6. Les 4 CARTES
            AchievementCard[] cards = new AchievementCard[4];
            for (int i = 0; i < 4; i++)
            {
                cards[i] = CreateCard(cardsContainer, i);
            }
            
            // 7. Bouton Retour
            GameObject btnGO = new GameObject("CloseButton");
            btnGO.transform.SetParent(canvasGO.transform, false);
            RectTransform btnRect = btnGO.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(1, 0);
            btnRect.anchorMax = new Vector2(1, 0);
            btnRect.pivot = new Vector2(1, 0);
            btnRect.anchoredPosition = new Vector2(-50, 50);
            btnRect.sizeDelta = new Vector2(200, 60);
            Image btnImg = btnGO.AddComponent<Image>();
            btnImg.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            Button btn = btnGO.AddComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            colors.highlightedColor = config.violetPastel;
            colors.pressedColor = config.violetPastel * 0.8f;
            btn.colors = colors;
            
            GameObject btnTextGO = new GameObject("Text");
            btnTextGO.transform.SetParent(btnGO.transform, false);
            RectTransform btnTextRect = btnTextGO.AddComponent<RectTransform>();
            btnTextRect.anchorMin = Vector2.zero;
            btnTextRect.anchorMax = Vector2.one;
            btnTextRect.sizeDelta = Vector2.zero;
            TMP_Text btnText = btnTextGO.AddComponent<TextMeshProUGUI>();
            btnText.text = "Retour";
            btnText.fontSize = 24;
            btnText.fontStyle = FontStyles.Bold;
            btnText.alignment = TextAlignmentOptions.Center;
            btnText.color = Color.white;
            
            // 8. Controller + View
            GameObject controllerGO = new GameObject("Controller");
            controllerGO.transform.SetParent(canvasGO.transform, false);
            
            AchievementsMenuController controller = controllerGO.AddComponent<AchievementsMenuController>();
            AchievementsMenuView view = controllerGO.AddComponent<AchievementsMenuView>();
            
            SerializedObject controllerSO = new SerializedObject(controller);
            controllerSO.FindProperty("config").objectReferenceValue = config;
            controllerSO.ApplyModifiedProperties();
            
            SerializedObject viewSO = new SerializedObject(view);
            viewSO.FindProperty("controller").objectReferenceValue = controller;
            viewSO.FindProperty("cardsContainer").objectReferenceValue = cardsContainer;
            viewSO.FindProperty("horizontalScrollbar").objectReferenceValue = scrollbar;
            
            SerializedProperty cardsProperty = viewSO.FindProperty("achievementCards");
            cardsProperty.arraySize = 4;
            for (int i = 0; i < 4; i++)
            {
                cardsProperty.GetArrayElementAtIndex(i).objectReferenceValue = cards[i];
            }
            
            viewSO.FindProperty("progressText").objectReferenceValue = progressText;
            viewSO.FindProperty("progressFillImage").objectReferenceValue = fillImg;
            viewSO.FindProperty("closeButton").objectReferenceValue = btn;
            viewSO.ApplyModifiedProperties();
            
            // Sauvegarder
            string path = "Assets/Scenes/AchievementsMenu.unity";
            EditorSceneManager.SaveScene(scene, path);
            
            Debug.Log("=== SCENE CREEE ===");
            Debug.Log("- ScrollView avec scrollbar custom");
            Debug.Log("- 4 cartes avec masque circulaire");
            Debug.Log("- Overlay noir + gros cadenas sur verrouillee");
            
            EditorUtility.DisplayDialog("Scene creee", 
                "Scene creee avec succes !\n\n" +
                "- ScrollView horizontal\n" +
                "- Scrollbar custom\n" +
                "- Masque circulaire\n" +
                "- Overlay noir sur verrouillee\n\n" +
                "LANCE LE JEU !", 
                "OK");
        }
        
        #endregion

        #region ScrollView
        
        private GameObject CreateScrollView(Transform parent, out Transform cardsContainer, out Scrollbar scrollbar)
        {
            // ScrollView
            GameObject scrollViewGO = new GameObject("ScrollView");
            scrollViewGO.transform.SetParent(parent, false);
            
            RectTransform scrollRect = scrollViewGO.AddComponent<RectTransform>();
            scrollRect.anchorMin = new Vector2(0.5f, 0.5f);
            scrollRect.anchorMax = new Vector2(0.5f, 0.5f);
            scrollRect.pivot = new Vector2(0.5f, 0.5f);
            scrollRect.anchoredPosition = new Vector2(0, -50);
            scrollRect.sizeDelta = new Vector2(1400, 500);
            
            ScrollRect scroll = scrollViewGO.AddComponent<ScrollRect>();
            scroll.horizontal = true;
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            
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
            
            scroll.viewport = viewportRect;
            
            // Content
            GameObject contentGO = new GameObject("Content");
            contentGO.transform.SetParent(viewportGO.transform, false);
            
            RectTransform contentRect = contentGO.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 0.5f);
            contentRect.anchorMax = new Vector2(0f, 0.5f);
            contentRect.pivot = new Vector2(0f, 0.5f);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(1200, 400);
            
            HorizontalLayoutGroup layout = contentGO.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 30;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            layout.padding = new RectOffset(50, 50, 0, 0);
            
            ContentSizeFitter fitter = contentGO.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            
            scroll.content = contentRect;
            
            // Scrollbar custom
            scrollbar = CreateCustomScrollbar(scrollViewGO.transform);
            scroll.horizontalScrollbar = scrollbar;
            
            cardsContainer = contentGO.transform;
            
            return scrollViewGO;
        }

        private Scrollbar CreateCustomScrollbar(Transform parent)
        {
            GameObject scrollbarGO = new GameObject("Scrollbar");
            scrollbarGO.transform.SetParent(parent, false);
            
            RectTransform rect = scrollbarGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0, 10);
            rect.sizeDelta = new Vector2(800, 12);
            
            // Background - rectangle arrondi transparent avec bordure blanche
            Image bgImg = scrollbarGO.AddComponent<Image>();
            bgImg.color = new Color(1f, 1f, 1f, 0.1f);
            
            Outline bgOutline = scrollbarGO.AddComponent<Outline>();
            bgOutline.effectColor = Color.white;
            bgOutline.effectDistance = new Vector2(2, -2);
            
            Scrollbar scrollbar = scrollbarGO.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.LeftToRight;
            
            // Sliding Area
            GameObject slidingAreaGO = new GameObject("Sliding Area");
            slidingAreaGO.transform.SetParent(scrollbarGO.transform, false);
            
            RectTransform slidingRect = slidingAreaGO.AddComponent<RectTransform>();
            slidingRect.anchorMin = Vector2.zero;
            slidingRect.anchorMax = Vector2.one;
            slidingRect.sizeDelta = new Vector2(-10, -4);
            slidingRect.anchoredPosition = Vector2.zero;
            
            // Handle - rectangle violet pastel
            GameObject handleGO = new GameObject("Handle");
            handleGO.transform.SetParent(slidingAreaGO.transform, false);
            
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

        #region Card Creation
        
        private AchievementCard CreateCard(Transform parent, int index)
        {
            // Carte
            GameObject cardGO = new GameObject($"Card_{index}");
            cardGO.transform.SetParent(parent, false);
            
            RectTransform rect = cardGO.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(250, 350);
            
            LayoutElement layoutElement = cardGO.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 250;
            layoutElement.preferredHeight = 350;
            
            // Background blanc
            Image cardBg = cardGO.AddComponent<Image>();
            cardBg.color = Color.white;
            
            Outline outline = cardGO.AddComponent<Outline>();
            outline.effectColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            outline.effectDistance = new Vector2(2, -2);
            
            // IconContainer avec masque circulaire VRAI
            GameObject iconContainerGO = new GameObject("IconContainer");
            iconContainerGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform iconContainerRect = iconContainerGO.AddComponent<RectTransform>();
            iconContainerRect.anchorMin = new Vector2(0.5f, 1);
            iconContainerRect.anchorMax = new Vector2(0.5f, 1);
            iconContainerRect.pivot = new Vector2(0.5f, 1);
            iconContainerRect.anchoredPosition = new Vector2(0, -30);
            iconContainerRect.sizeDelta = new Vector2(150, 150);
            
            // Image du masque (cercle blanc)
            Image maskImg = iconContainerGO.AddComponent<Image>();
            Texture2D circleTex = CreateCircleTexture(128);
            Sprite circleSprite = Sprite.Create(circleTex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
            maskImg.sprite = circleSprite;
            maskImg.color = Color.white;
            
            // Mask component
            Mask mask = iconContainerGO.AddComponent<Mask>();
            mask.showMaskGraphic = false;
            
            // Icon image (ENFANT - sera rognee en cercle)
            GameObject iconGO = new GameObject("Icon");
            iconGO.transform.SetParent(iconContainerGO.transform, false);
            
            RectTransform iconRect = iconGO.AddComponent<RectTransform>();
            iconRect.anchorMin = Vector2.zero;
            iconRect.anchorMax = Vector2.one;
            iconRect.sizeDelta = Vector2.zero;
            iconRect.anchoredPosition = Vector2.zero;
            
            Image iconImg = iconGO.AddComponent<Image>();
            iconImg.color = new Color(0.9f, 0.3f, 0.2f, 1f);
            iconImg.raycastTarget = false;
            
            // Overlay noir (alpha 100%) pour verrouillee
            GameObject overlayGO = new GameObject("LockOverlay");
            overlayGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform overlayRect = overlayGO.AddComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.sizeDelta = Vector2.zero;
            overlayRect.anchoredPosition = Vector2.zero;
            
            Image overlayImg = overlayGO.AddComponent<Image>();
            overlayImg.color = new Color(0f, 0f, 0f, 1f); // Noir alpha 100%
            overlayImg.raycastTarget = false;
            
            // GROS cadenas (prend presque toute la carte)
            GameObject lockGO = new GameObject("LockIcon");
            lockGO.transform.SetParent(overlayGO.transform, false);
            
            RectTransform lockRect = lockGO.AddComponent<RectTransform>();
            lockRect.anchorMin = new Vector2(0.5f, 0.5f);
            lockRect.anchorMax = new Vector2(0.5f, 0.5f);
            lockRect.pivot = new Vector2(0.5f, 0.5f);
            lockRect.anchoredPosition = Vector2.zero;
            lockRect.sizeDelta = new Vector2(180, 180); // GROS
            
            Image lockImg = lockGO.AddComponent<Image>();
            lockImg.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            lockImg.raycastTarget = false;
            
            GameObject lockTextGO = new GameObject("LockText");
            lockTextGO.transform.SetParent(lockGO.transform, false);
            
            RectTransform lockTextRect = lockTextGO.AddComponent<RectTransform>();
            lockTextRect.anchorMin = Vector2.zero;
            lockTextRect.anchorMax = Vector2.one;
            lockTextRect.sizeDelta = Vector2.zero;
            
            TMP_Text lockText = lockTextGO.AddComponent<TextMeshProUGUI>();
            lockText.text = "X"; // Remplace par ton icone de cadenas
            lockText.fontSize = 120; // GROS
            lockText.fontStyle = FontStyles.Bold;
            lockText.alignment = TextAlignmentOptions.Center;
            lockText.color = new Color(0.7f, 0.7f, 0.7f, 1f);
            
            // Titre
            GameObject titleGO = new GameObject("Title");
            titleGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform titleRect = titleGO.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.5f);
            titleRect.anchorMax = new Vector2(1, 0.5f);
            titleRect.pivot = new Vector2(0.5f, 1);
            titleRect.anchoredPosition = new Vector2(0, -30);
            titleRect.sizeDelta = new Vector2(-20, 40);
            
            TMP_Text titleText = titleGO.AddComponent<TextMeshProUGUI>();
            titleText.text = "Titre";
            titleText.fontSize = 22;
            titleText.fontStyle = FontStyles.Bold;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.black;
            
            // Description
            GameObject descGO = new GameObject("Description");
            descGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform descRect = descGO.AddComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0, 0);
            descRect.anchorMax = new Vector2(1, 0.5f);
            descRect.pivot = new Vector2(0.5f, 1);
            descRect.anchoredPosition = new Vector2(0, -80);
            descRect.sizeDelta = new Vector2(-20, -20);
            
            TMP_Text descText = descGO.AddComponent<TextMeshProUGUI>();
            descText.text = "Description";
            descText.fontSize = 16;
            descText.alignment = TextAlignmentOptions.Top;
            descText.color = Color.black;
            
            // Component
            AchievementCard card = cardGO.AddComponent<AchievementCard>();
            
            SerializedObject so = new SerializedObject(card);
            so.FindProperty("cardBackground").objectReferenceValue = cardBg;
            so.FindProperty("iconImage").objectReferenceValue = iconImg;
            so.FindProperty("lockOverlay").objectReferenceValue = overlayImg;
            so.FindProperty("lockIcon").objectReferenceValue = lockImg;
            so.FindProperty("titleText").objectReferenceValue = titleText;
            so.FindProperty("descriptionText").objectReferenceValue = descText;
            so.FindProperty("config").objectReferenceValue = config;
            so.ApplyModifiedProperties();
            
            return card;
        }
        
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