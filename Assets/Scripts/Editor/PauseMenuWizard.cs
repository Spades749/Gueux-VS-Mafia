#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEditor.SceneManagement;

namespace UI.PauseMenu.Editor
{
    public class PauseMenuWizard : EditorWindow
    {
        private Canvas targetCanvas = null;
        private bool createMenuButton = true;

        [MenuItem("Gueux VS Mafia/Setup/Create Pause Menu")]
        private static void ShowWindow()
        {
            var window = GetWindow<PauseMenuWizard>();
            window.titleContent = new GUIContent("Pause Menu Setup");
            window.minSize = new Vector2(500, 400);
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Label("Pause Menu", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            targetCanvas = (Canvas)EditorGUILayout.ObjectField("Canvas Combat", targetCanvas, typeof(Canvas), true);
            createMenuButton = EditorGUILayout.Toggle("Créer bouton Menu", createMenuButton);
            
            if (targetCanvas == null && GUILayout.Button("Chercher Canvas"))
            {
                targetCanvas = FindCanvasInScene();
            }
            
            GUILayout.Space(10);
            GUI.enabled = targetCanvas != null;
            
            if (GUILayout.Button("CRÉER", GUILayout.Height(50)))
            {
                CreatePauseMenuSystem();
            }
            
            GUI.enabled = true;
        }

        private Canvas FindCanvasInScene()
        {
            Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            if (canvases.Length > 0)
            {
                foreach (var canvas in canvases)
                {
                    if (canvas.name.Contains("Combat") || canvas.gameObject.scene.name == "Combat")
                        return canvas;
                }
                return canvases[0];
            }
            return null;
        }

        private void CreatePauseMenuSystem()
        {
            if (targetCanvas == null) return;
            
            var existingMenu = targetCanvas.GetComponentInChildren<UI.PauseMenu.View.PauseMenuView>(true);
            if (existingMenu != null) DestroyImmediate(existingMenu.gameObject);
            
            var existingButton = targetCanvas.transform.Find("MenuButton");
            if (existingButton != null) DestroyImmediate(existingButton.gameObject);
            
            GameObject pauseMenuGO = CreatePauseMenuUI(targetCanvas.transform);
            
            if (createMenuButton)
            {
                CreateMenuButton(targetCanvas.transform, pauseMenuGO);
            }
            
            Selection.activeGameObject = pauseMenuGO;
            EditorSceneManager.MarkSceneDirty(targetCanvas.gameObject.scene);
            EditorUtility.DisplayDialog("Créé", "Menu Pause créé !\n\nAssigne UI/Escape !", "OK");
        }

        private GameObject CreatePauseMenuUI(Transform parent)
        {
            GameObject rootGO = new GameObject("PauseMenu");
            rootGO.transform.SetParent(parent, false);
            
            RectTransform rootRect = rootGO.AddComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.sizeDelta = Vector2.zero;
            rootRect.anchoredPosition = Vector2.zero;
            
            CanvasGroup canvasGroup = rootGO.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            
            Image bgOverlay = rootGO.AddComponent<Image>();
            bgOverlay.color = new Color(0f, 0f, 0f, 0.75f);
            bgOverlay.raycastTarget = true;
            
            GameObject panelGO = new GameObject("Panel");
            panelGO.transform.SetParent(rootGO.transform, false);
            
            RectTransform panelRect = panelGO.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.2f, 0.15f);
            panelRect.anchorMax = new Vector2(0.8f, 0.85f);
            panelRect.sizeDelta = Vector2.zero;
            panelRect.anchoredPosition = Vector2.zero;
            
            Image panelBg = panelGO.AddComponent<Image>();
            panelBg.color = new Color(0.15f, 0.15f, 0.15f, 0.95f);
            
            VerticalLayoutGroup panelLayout = panelGO.AddComponent<VerticalLayoutGroup>();
            panelLayout.padding = new RectOffset(30, 30, 30, 30);
            panelLayout.spacing = 15f;
            panelLayout.childAlignment = TextAnchor.UpperCenter;
            panelLayout.childControlWidth = true;
            panelLayout.childControlHeight = false;
            panelLayout.childForceExpandWidth = true;
            
            GameObject titleGO = new GameObject("TitleText");
            titleGO.transform.SetParent(panelGO.transform, false);
            
            LayoutElement titleLayoutElem = titleGO.AddComponent<LayoutElement>();
            titleLayoutElem.preferredHeight = 70f;
            
            TMP_Text titleText = titleGO.AddComponent<TextMeshProUGUI>();
            titleText.text = "PAUSE";
            titleText.fontSize = 60;
            titleText.fontStyle = FontStyles.Bold;
            titleText.color = new Color(0.72f, 0.58f, 0.96f, 1f);
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.enableAutoSizing = true;
            titleText.fontSizeMin = 30;
            titleText.fontSizeMax = 60;
            
            GameObject buttonsGO = new GameObject("ButtonsContainer");
            buttonsGO.transform.SetParent(panelGO.transform, false);
            
            LayoutElement buttonsLayoutElem = buttonsGO.AddComponent<LayoutElement>();
            buttonsLayoutElem.flexibleHeight = 1f;
            
            VerticalLayoutGroup buttonsLayout = buttonsGO.AddComponent<VerticalLayoutGroup>();
            buttonsLayout.spacing = 12f;
            buttonsLayout.childAlignment = TextAnchor.MiddleCenter;
            buttonsLayout.childControlWidth = true;
            buttonsLayout.childControlHeight = true;
            buttonsLayout.childForceExpandWidth = true;
            buttonsLayout.childForceExpandHeight = true;
            
            CreateButton("ResumeButton", "REPRENDRE", new Color(0.2f, 0.8f, 0.2f, 1f), buttonsGO.transform);
            CreateButton("OptionsButton", "OPTIONS", new Color(0.3f, 0.3f, 0.3f, 1f), buttonsGO.transform);
            CreateButton("MainMenuButton", "MENU PRINCIPAL", new Color(0.3f, 0.3f, 0.3f, 1f), buttonsGO.transform);
            CreateButton("QuitButton", "QUITTER", new Color(0.8f, 0.2f, 0.2f, 1f), buttonsGO.transform);
            
            var view = rootGO.AddComponent<UI.PauseMenu.View.PauseMenuView>();
            
            SerializedObject so = new SerializedObject(view);
            so.FindProperty("canvasGroup").objectReferenceValue = canvasGroup;
            so.FindProperty("resumeButton").objectReferenceValue = buttonsGO.transform.Find("ResumeButton").GetComponent<Button>();
            so.FindProperty("optionsButton").objectReferenceValue = buttonsGO.transform.Find("OptionsButton").GetComponent<Button>();
            so.FindProperty("mainMenuButton").objectReferenceValue = buttonsGO.transform.Find("MainMenuButton").GetComponent<Button>();
            so.FindProperty("quitButton").objectReferenceValue = buttonsGO.transform.Find("QuitButton").GetComponent<Button>();
            so.FindProperty("backgroundOverlay").objectReferenceValue = bgOverlay;
            so.FindProperty("showDebugLogs").boolValue = false;
            so.ApplyModifiedProperties();
            
            return rootGO;
        }

        private GameObject CreateMenuButton(Transform parent, GameObject pauseMenuGO)
        {
            GameObject buttonGO = new GameObject("MenuButton");
            buttonGO.transform.SetParent(parent, false);
            
            RectTransform buttonRect = buttonGO.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0f, 1f);
            buttonRect.anchorMax = new Vector2(0f, 1f);
            buttonRect.pivot = new Vector2(0f, 1f);
            buttonRect.anchoredPosition = new Vector2(20f, -20f);
            buttonRect.sizeDelta = new Vector2(100f, 50f);
            
            Image buttonImage = buttonGO.AddComponent<Image>();
            buttonImage.color = new Color(0.72f, 0.58f, 0.96f, 0.9f);
            
            Button button = buttonGO.AddComponent<Button>();
            
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(buttonGO.transform, false);
            
            RectTransform textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            textRect.anchoredPosition = Vector2.zero;
            
            TMP_Text buttonText = textGO.AddComponent<TextMeshProUGUI>();
            buttonText.text = "MENU";
            buttonText.fontSize = 24;
            buttonText.fontStyle = FontStyles.Bold;
            buttonText.color = Color.white;
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.enableAutoSizing = true;
            buttonText.fontSizeMin = 16;
            buttonText.fontSizeMax = 24;
            
            var pauseMenuView = pauseMenuGO.GetComponent<UI.PauseMenu.View.PauseMenuView>();
            if (pauseMenuView != null)
            {
                button.onClick.AddListener(() => pauseMenuView.ToggleMenuFromButton());
            }
            
            return buttonGO;
        }

        private void CreateButton(string name, string text, Color color, Transform parent)
        {
            GameObject buttonGO = new GameObject(name);
            buttonGO.transform.SetParent(parent, false);
            
            LayoutElement layoutElem = buttonGO.AddComponent<LayoutElement>();
            layoutElem.minHeight = 55f;
            layoutElem.preferredHeight = 65f;
            
            Image buttonImage = buttonGO.AddComponent<Image>();
            buttonImage.color = color;
            
            Button button = buttonGO.AddComponent<Button>();
            
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(buttonGO.transform, false);
            
            RectTransform textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            textRect.anchoredPosition = Vector2.zero;
            
            TMP_Text buttonText = textGO.AddComponent<TextMeshProUGUI>();
            buttonText.text = text;
            buttonText.fontSize = 26;
            buttonText.fontStyle = FontStyles.Bold;
            buttonText.color = Color.white;
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.enableAutoSizing = true;
            buttonText.fontSizeMin = 16;
            buttonText.fontSizeMax = 26;
        }
    }
}
#endif