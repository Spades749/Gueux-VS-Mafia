#if UNITY_EDITOR
using UI.CardCollection;
using UI.CardCollection.Components;
using UI.CardCollection.Controller;
using UI.CardCollection.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Editor
{
    /// <summary>
    /// Wizard COMPLET pour creer le menu Collection de Cartes
    /// </summary>
    public class CardCollectionCompleteWizard : EditorWindow
    {
        #region Fields
        
        private CardCollectionConfig config;
        private GameObject carte1Prefab;
        
        #endregion

        #region Menu Item
        
        [MenuItem("Gueux VS Mafia/Setup/Create Card Collection (COMPLETE)")]
        private static void ShowWindow()
        {
            CardCollectionCompleteWizard window = GetWindow<CardCollectionCompleteWizard>();
            window.titleContent = new GUIContent("Card Collection Complete");
            window.minSize = new Vector2(450, 250);
            window.Show();
        }
        
        #endregion

        #region GUI
        
        private void OnGUI()
        {
            GUILayout.Label("Card Collection Menu - COMPLET", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            EditorGUILayout.HelpBox(
                "Cree TOUT le menu Collection de Cartes :\n\n" +
                "1. Utilise ton prefab Carte 1 dans la collection\n" +
                "2. Scroll vertical\n" +
                "3. Filtres et tri fonctionnels\n" +
                "4. Panneau detail avec carte plus grosse\n" +
                "5. Progress bar\n\n" +
                "REQUIS: Ton prefab Carte 1 doit avoir CardController", 
                MessageType.Info);
            
            GUILayout.Space(10);
            
            config = EditorGUILayout.ObjectField("Config", config, typeof(CardCollectionConfig), false) as CardCollectionConfig;
            carte1Prefab = EditorGUILayout.ObjectField("Prefab Carte 1", carte1Prefab, typeof(GameObject), false) as GameObject;
            
            GUILayout.Space(10);
            
            if (config == null)
            {
                EditorGUILayout.HelpBox("Assigne CardCollectionConfig", MessageType.Warning);
            }
            
            if (carte1Prefab == null)
            {
                EditorGUILayout.HelpBox("Assigne ton prefab Carte 1", MessageType.Warning);
            }
            
            GUILayout.Space(10);
            
            GUI.enabled = config != null && carte1Prefab != null;
            if (GUILayout.Button("CREER LA SCENE COMPLETE", GUILayout.Height(50)))
            {
                CreateCompleteScene();
            }
            GUI.enabled = true;
        }
        
        #endregion

        #region Scene Creation
        
        private void CreateCompleteScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            
            // 1. Canvas
            GameObject canvasGO = CreateCanvas();
            
            // 2. Background
            CreateBackground(canvasGO.transform);
            
            // 3. Titre
            CreateTitle(canvasGO.transform);
            
            // 4. Progress Bar
            Image progressFill;
            TMP_Text progressText;
            CreateProgressBar(canvasGO.transform, out progressFill, out progressText);
            
            // 5. Filtres
            Button filterAll, filterUnlocked, filterLocked;
            CreateFilterButtons(canvasGO.transform, out filterAll, out filterUnlocked, out filterLocked);
            
            // 6. Tri
            Button sortName, sortDamage, sortUnlock;
            CreateSortButtons(canvasGO.transform, out sortName, out sortDamage, out sortUnlock);
            
            // 7. ScrollView
            Transform cardsContainer;
            Scrollbar scrollbar;
            CreateScrollView(canvasGO.transform, out cardsContainer, out scrollbar);
            
            // 8. Prefab CollectionCard avec Carte 1 dedans
            CollectionCard cardPrefab = CreateCollectionCardPrefab();
            
            // 9. Panneau detail
            GameObject detailPanel;
            GameObject detailCardInstance;
            TMP_Text detailDesc;
            Button closeDetail;
            CreateDetailPanel(canvasGO.transform, out detailPanel, out detailCardInstance, out detailDesc, out closeDetail);
            
            // 10. Bouton Retour
            Button closeButton = CreateCloseButton(canvasGO.transform);
            
            // 11. Controller + View
            CreateControllerAndView(canvasGO.transform, cardsContainer, cardPrefab, scrollbar,
                filterAll, filterUnlocked, filterLocked, sortName, sortDamage, sortUnlock,
                progressFill, progressText, closeButton, detailPanel, detailCardInstance, detailDesc, closeDetail);
            
            // Sauvegarder
            string scenePath = "Assets/Scenes/CardCollectionMenu.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            
            // Sauvegarder le prefab
            string prefabPath = "Assets/Prefabs/CollectionCard.prefab";
            PrefabUtility.SaveAsPrefabAsset(cardPrefab.gameObject, prefabPath);
            
            Debug.Log("=== SCENE COMPLETE CREEE ===");
            Debug.Log("Scene: " + scenePath);
            Debug.Log("Prefab: " + prefabPath);
            
            EditorUtility.DisplayDialog("Scene creee", 
                "Menu Collection de Cartes cree !\n\n" +
                "TOUT est configure :\n" +
                "- Cartes avec ton prefab Carte 1\n" +
                "- Filtres et tri fonctionnels\n" +
                "- Panneau detail avec carte grosse\n\n" +
                "LANCE LA SCENE !", 
                "OK");
        }
        
        #endregion

        #region Canvas
        
        private GameObject CreateCanvas()
        {
            GameObject canvasGO = new GameObject("CardCollectionCanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasGO.AddComponent<GraphicRaycaster>();
            
            return canvasGO;
        }
        
        #endregion

        #region UI Elements
        
        private void CreateBackground(Transform parent)
        {
            GameObject bgGO = new GameObject("Background");
            bgGO.transform.SetParent(parent, false);
            
            RectTransform rect = bgGO.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            
            Image img = bgGO.AddComponent<Image>();
            img.color = config.BackgroundColor;
        }

        private void CreateTitle(Transform parent)
        {
            GameObject titleGO = new GameObject("Title");
            titleGO.transform.SetParent(parent, false);
            
            RectTransform rect = titleGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(50, -30);
            rect.sizeDelta = new Vector2(500, 60);
            
            TMP_Text text = titleGO.AddComponent<TextMeshProUGUI>();
            text.text = "Collection de cartes";
            text.fontSize = 48;
            text.fontStyle = FontStyles.Bold;
            text.color = Color.white;
        }

        private void CreateProgressBar(Transform parent, out Image fillImage, out TMP_Text progressText)
        {
            GameObject progressGO = new GameObject("ProgressBar");
            progressGO.transform.SetParent(parent, false);
            
            RectTransform rect = progressGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(1, 1);
            rect.anchoredPosition = new Vector2(-50, -30);
            rect.sizeDelta = new Vector2(250, 40);
            
            Image bg = progressGO.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            
            GameObject fillGO = new GameObject("Fill");
            fillGO.transform.SetParent(progressGO.transform, false);
            
            RectTransform fillRect = fillGO.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            
            fillImage = fillGO.AddComponent<Image>();
            fillImage.color = config.VioletPastel;
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillAmount = 0f;
            
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(progressGO.transform, false);
            
            RectTransform textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            
            progressText = textGO.AddComponent<TextMeshProUGUI>();
            progressText.text = "0 / 0 cartes";
            progressText.fontSize = 18;
            progressText.alignment = TextAlignmentOptions.Center;
            progressText.color = Color.white;
        }

        private void CreateFilterButtons(Transform parent, out Button all, out Button unlocked, out Button locked)
        {
            GameObject filterContainerGO = new GameObject("FilterButtons");
            filterContainerGO.transform.SetParent(parent, false);
            
            RectTransform containerRect = filterContainerGO.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0, 1);
            containerRect.anchorMax = new Vector2(0, 1);
            containerRect.pivot = new Vector2(0, 1);
            containerRect.anchoredPosition = new Vector2(50, -110);
            containerRect.sizeDelta = new Vector2(600, 50);
            
            HorizontalLayoutGroup layout = filterContainerGO.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            
            all = CreateButton(filterContainerGO.transform, "Toutes", 180);
            unlocked = CreateButton(filterContainerGO.transform, "Debloquees", 180);
            locked = CreateButton(filterContainerGO.transform, "Verrouillees", 180);
        }

        private void CreateSortButtons(Transform parent, out Button name, out Button damage, out Button unlock)
        {
            GameObject sortContainerGO = new GameObject("SortButtons");
            sortContainerGO.transform.SetParent(parent, false);
            
            RectTransform containerRect = sortContainerGO.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(1, 1);
            containerRect.anchorMax = new Vector2(1, 1);
            containerRect.pivot = new Vector2(1, 1);
            containerRect.anchoredPosition = new Vector2(-50, -110);
            containerRect.sizeDelta = new Vector2(500, 50);
            
            HorizontalLayoutGroup layout = sortContainerGO.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            
            name = CreateButton(sortContainerGO.transform, "Nom", 150);
            damage = CreateButton(sortContainerGO.transform, "Degats", 150);
            unlock = CreateButton(sortContainerGO.transform, "Unlock", 150);
        }

        private Button CreateButton(Transform parent, string label, float width)
        {
            GameObject btnGO = new GameObject(label + "Button");
            btnGO.transform.SetParent(parent, false);
            
            RectTransform rect = btnGO.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(width, 50);
            
            Image img = btnGO.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            
            Button btn = btnGO.AddComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            colors.highlightedColor = config.VioletPastel;
            colors.pressedColor = config.VioletPastel * 0.8f;
            btn.colors = colors;
            
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(btnGO.transform, false);
            
            RectTransform textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            
            TMP_Text text = textGO.AddComponent<TextMeshProUGUI>();
            text.text = label;
            text.fontSize = 20;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
            
            return btn;
        }

        private Button CreateCloseButton(Transform parent)
        {
            GameObject btnGO = new GameObject("CloseButton");
            btnGO.transform.SetParent(parent, false);
            
            RectTransform rect = btnGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1, 0);
            rect.anchorMax = new Vector2(1, 0);
            rect.pivot = new Vector2(1, 0);
            rect.anchoredPosition = new Vector2(-50, 50);
            rect.sizeDelta = new Vector2(200, 60);
            
            Image img = btnGO.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            
            Button btn = btnGO.AddComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            colors.highlightedColor = config.VioletPastel;
            colors.pressedColor = config.VioletPastel * 0.8f;
            btn.colors = colors;
            
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(btnGO.transform, false);
            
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
            
            return btn;
        }
        
        #endregion

        #region ScrollView
        
        private void CreateScrollView(Transform parent, out Transform cardsContainer, out Scrollbar scrollbar)
        {
            GameObject scrollViewGO = new GameObject("ScrollView");
            scrollViewGO.transform.SetParent(parent, false);
            
            RectTransform scrollRect = scrollViewGO.AddComponent<RectTransform>();
            scrollRect.anchorMin = new Vector2(0.5f, 0.5f);
            scrollRect.anchorMax = new Vector2(0.5f, 0.5f);
            scrollRect.pivot = new Vector2(0.5f, 0.5f);
            scrollRect.anchoredPosition = new Vector2(0, -60);
            scrollRect.sizeDelta = new Vector2(1500, 600);
            
            ScrollRect scroll = scrollViewGO.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            
            // Viewport avec sprite
            GameObject viewportGO = new GameObject("Viewport");
            viewportGO.transform.SetParent(scrollViewGO.transform, false);
            
            RectTransform viewportRect = viewportGO.AddComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.sizeDelta = new Vector2(-30, 0);
            viewportRect.anchoredPosition = new Vector2(-15, 0);
            
            Image viewportImg = viewportGO.AddComponent<Image>();
            Texture2D whiteTex = new Texture2D(1, 1);
            whiteTex.SetPixel(0, 0, Color.white);
            whiteTex.Apply();
            viewportImg.sprite = Sprite.Create(whiteTex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
            viewportImg.color = Color.white;
            
            Mask mask = viewportGO.AddComponent<Mask>();
            mask.showMaskGraphic = false;
            
            scroll.viewport = viewportRect;
            
            // Content
            GameObject contentGO = new GameObject("Content");
            contentGO.transform.SetParent(viewportGO.transform, false);
            
            RectTransform contentRect = contentGO.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(0, 600);
            
            GridLayoutGroup grid = contentGO.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(config.CardWidth, config.CardHeight);
            grid.spacing = new Vector2(config.HorizontalSpacing, config.VerticalSpacing);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = config.CardsPerRow;
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.padding = new RectOffset(20, 20, 20, 20);
            
            ContentSizeFitter fitter = contentGO.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            
            scroll.content = contentRect;
            
            // Scrollbar
            scrollbar = CreateVerticalScrollbar(scrollViewGO.transform);
            scroll.verticalScrollbar = scrollbar;
            
            cardsContainer = contentGO.transform;
        }

        private Scrollbar CreateVerticalScrollbar(Transform parent)
        {
            GameObject scrollbarGO = new GameObject("Scrollbar");
            scrollbarGO.transform.SetParent(parent, false);
            
            RectTransform rect = scrollbarGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(20, 0);
            
            Image bg = scrollbarGO.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            
            Scrollbar scrollbar = scrollbarGO.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            
            GameObject slidingAreaGO = new GameObject("Sliding Area");
            slidingAreaGO.transform.SetParent(scrollbarGO.transform, false);
            
            RectTransform slidingRect = slidingAreaGO.AddComponent<RectTransform>();
            slidingRect.anchorMin = Vector2.zero;
            slidingRect.anchorMax = Vector2.one;
            slidingRect.sizeDelta = new Vector2(-4, -4);
            
            GameObject handleGO = new GameObject("Handle");
            handleGO.transform.SetParent(slidingAreaGO.transform, false);
            
            RectTransform handleRect = handleGO.AddComponent<RectTransform>();
            handleRect.anchorMin = Vector2.zero;
            handleRect.anchorMax = Vector2.one;
            handleRect.sizeDelta = Vector2.zero;
            
            Image handleImg = handleGO.AddComponent<Image>();
            handleImg.color = config.VioletPastel;
            
            scrollbar.handleRect = handleRect;
            scrollbar.targetGraphic = handleImg;
            
            return scrollbar;
        }
        
        #endregion

        #region Collection Card Prefab
        
        private CollectionCard CreateCollectionCardPrefab()
        {
            GameObject cardGO = new GameObject("CollectionCard");
            
            RectTransform rect = cardGO.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(config.CardWidth, config.CardHeight);
            
            // Instancier ton prefab Carte 1 dedans
            GameObject carte1Instance = Instantiate(carte1Prefab, cardGO.transform);
            carte1Instance.name = "Carte1";
            
            RectTransform carte1Rect = carte1Instance.GetComponent<RectTransform>();
            if (carte1Rect != null)
            {
                carte1Rect.anchorMin = new Vector2(0.5f, 0.5f);
                carte1Rect.anchorMax = new Vector2(0.5f, 0.5f);
                carte1Rect.pivot = new Vector2(0.5f, 0.5f);
                carte1Rect.anchoredPosition = Vector2.zero;
                // Garder sa taille originale
            }
            
            // Lock Overlay
            GameObject overlayGO = new GameObject("LockOverlay");
            overlayGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform overlayRect = overlayGO.AddComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.sizeDelta = Vector2.zero;
            
            Image overlayImg = overlayGO.AddComponent<Image>();
            overlayImg.color = new Color(0f, 0f, 0f, 1f);
            
            GameObject lockTextGO = new GameObject("LockText");
            lockTextGO.transform.SetParent(overlayGO.transform, false);
            
            RectTransform lockTextRect = lockTextGO.AddComponent<RectTransform>();
            lockTextRect.anchorMin = new Vector2(0.5f, 0.5f);
            lockTextRect.anchorMax = new Vector2(0.5f, 0.5f);
            lockTextRect.sizeDelta = new Vector2(150, 150);
            
            TMP_Text lockText = lockTextGO.AddComponent<TextMeshProUGUI>();
            lockText.text = "?";
            lockText.fontSize = 120;
            lockText.fontStyle = FontStyles.Bold;
            lockText.alignment = TextAlignmentOptions.Center;
            lockText.color = new Color(0.7f, 0.7f, 0.7f, 1f);
            
            // Outline pour glow
            Outline outline = cardGO.AddComponent<Outline>();
            outline.effectColor = config.GlowColor;
            outline.effectDistance = config.GlowDistance;
            outline.enabled = false;
            
            // Component CollectionCard
            CollectionCard card = cardGO.AddComponent<CollectionCard>();
            
            CardController cardController = carte1Instance.GetComponent<CardController>();
            
            SerializedObject so = new SerializedObject(card);
            so.FindProperty("cardController").objectReferenceValue = cardController;
            so.FindProperty("lockOverlay").objectReferenceValue = overlayGO;
            so.FindProperty("glowOutline").objectReferenceValue = outline;
            so.FindProperty("config").objectReferenceValue = config;
            so.ApplyModifiedProperties();
            
            return card;
        }
        
        #endregion

        #region Detail Panel
        
        private void CreateDetailPanel(Transform parent, out GameObject panel, out GameObject cardInstance,
            out TMP_Text description, out Button closeButton)
        {
            panel = new GameObject("CardDetailPanel");
            panel.transform.SetParent(parent, false);
            panel.SetActive(false);
            
            RectTransform panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.sizeDelta = Vector2.zero;
            
            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = new Color(0f, 0f, 0f, 0.85f);
            
            GameObject containerGO = new GameObject("DetailContainer");
            containerGO.transform.SetParent(panel.transform, false);
            
            RectTransform containerRect = containerGO.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.pivot = new Vector2(0.5f, 0.5f);
            containerRect.anchoredPosition = Vector2.zero;
            containerRect.sizeDelta = new Vector2(1400, 800);
            
            Image containerBg = containerGO.AddComponent<Image>();
            containerBg.color = new Color(0.95f, 0.95f, 0.95f, 1f);
            
            // Instancier Carte 1 GROSSE a gauche
            cardInstance = Instantiate(carte1Prefab, containerGO.transform);
            cardInstance.name = "CardInstance";
            
            RectTransform cardRect = cardInstance.GetComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0, 0.5f);
            cardRect.anchorMax = new Vector2(0, 0.5f);
            cardRect.pivot = new Vector2(0, 0.5f);
            cardRect.anchoredPosition = new Vector2(80, 0);
            cardRect.sizeDelta = new Vector2(350, 500); // GROSSE
            
            // Description a droite
            GameObject descGO = new GameObject("DescriptionText");
            descGO.transform.SetParent(containerGO.transform, false);
            
            RectTransform descRect = descGO.AddComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0.35f, 0.2f);
            descRect.anchorMax = new Vector2(0.95f, 0.9f);
            descRect.offsetMin = new Vector2(20, 20);
            descRect.offsetMax = new Vector2(-20, -20);
            
            description = descGO.AddComponent<TextMeshProUGUI>();
            description.text = "Description de la carte ici...";
            description.fontSize = 24;
            description.alignment = TextAlignmentOptions.TopLeft;
            description.enableWordWrapping = true;
            description.color = Color.black;
            
            // Bouton Fermer
            GameObject btnGO = new GameObject("CloseButton");
            btnGO.transform.SetParent(containerGO.transform, false);
            
            RectTransform btnRect = btnGO.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0);
            btnRect.anchorMax = new Vector2(0.5f, 0);
            btnRect.pivot = new Vector2(0.5f, 0);
            btnRect.anchoredPosition = new Vector2(0, 40);
            btnRect.sizeDelta = new Vector2(250, 60);
            
            Image btnImg = btnGO.AddComponent<Image>();
            btnImg.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            
            closeButton = btnGO.AddComponent<Button>();
            ColorBlock colors = closeButton.colors;
            colors.normalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            colors.highlightedColor = config.VioletPastel;
            colors.pressedColor = config.VioletPastel * 0.8f;
            closeButton.colors = colors;
            
            GameObject btnTextGO = new GameObject("Text");
            btnTextGO.transform.SetParent(btnGO.transform, false);
            
            RectTransform btnTextRect = btnTextGO.AddComponent<RectTransform>();
            btnTextRect.anchorMin = Vector2.zero;
            btnTextRect.anchorMax = Vector2.one;
            btnTextRect.sizeDelta = Vector2.zero;
            
            TMP_Text btnText = btnTextGO.AddComponent<TextMeshProUGUI>();
            btnText.text = "Fermer";
            btnText.fontSize = 28;
            btnText.fontStyle = FontStyles.Bold;
            btnText.alignment = TextAlignmentOptions.Center;
            btnText.color = Color.white;
        }
        
        #endregion

        #region Controller and View
        
        private void CreateControllerAndView(Transform parent, Transform cardsContainer, CollectionCard cardPrefab,
            Scrollbar scrollbar, Button filterAll, Button filterUnlocked, Button filterLocked,
            Button sortName, Button sortDamage, Button sortUnlock, Image progressFill, TMP_Text progressText,
            Button closeButton, GameObject detailPanel, GameObject detailCardInstance, TMP_Text detailDesc, Button closeDetail)
        {
            GameObject controllerGO = new GameObject("Controller");
            controllerGO.transform.SetParent(parent, false);
            
            CardCollectionController controller = controllerGO.AddComponent<CardCollectionController>();
            CardCollectionView view = controllerGO.AddComponent<CardCollectionView>();
            
            SerializedObject controllerSO = new SerializedObject(controller);
            controllerSO.FindProperty("config").objectReferenceValue = config;
            controllerSO.ApplyModifiedProperties();
            
            CardController detailCardController = detailCardInstance.GetComponent<CardController>();
            
            SerializedObject viewSO = new SerializedObject(view);
            viewSO.FindProperty("controller").objectReferenceValue = controller;
            viewSO.FindProperty("cardsContainer").objectReferenceValue = cardsContainer;
            viewSO.FindProperty("cardPrefab").objectReferenceValue = cardPrefab;
            viewSO.FindProperty("progressText").objectReferenceValue = progressText;
            viewSO.FindProperty("progressFillImage").objectReferenceValue = progressFill;
            viewSO.FindProperty("closeButton").objectReferenceValue = closeButton;
            viewSO.FindProperty("verticalScrollbar").objectReferenceValue = scrollbar;
            viewSO.FindProperty("filterAllButton").objectReferenceValue = filterAll;
            viewSO.FindProperty("filterUnlockedButton").objectReferenceValue = filterUnlocked;
            viewSO.FindProperty("filterLockedButton").objectReferenceValue = filterLocked;
            viewSO.FindProperty("sortNameButton").objectReferenceValue = sortName;
            viewSO.FindProperty("sortDamageButton").objectReferenceValue = sortDamage;
            viewSO.FindProperty("sortUnlockButton").objectReferenceValue = sortUnlock;
            viewSO.FindProperty("cardDetailPanel").objectReferenceValue = detailPanel;
            viewSO.FindProperty("cardDetailController").objectReferenceValue = detailCardController;
            viewSO.FindProperty("detailDescription").objectReferenceValue = detailDesc;
            viewSO.FindProperty("closeDetailButton").objectReferenceValue = closeDetail;
            viewSO.ApplyModifiedProperties();
        }
        
        #endregion
    }
}
#endif