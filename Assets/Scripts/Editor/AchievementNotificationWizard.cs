#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

namespace UI.Achievements.Editor
{
    /// <summary>
    /// Wizard pour creer l'UI de notification de succes
    /// </summary>
    public class AchievementNotificationWizard : EditorWindow
    {
        [MenuItem("Gueux VS Mafia/Setup/Create Achievement Notification")]
        private static void ShowWindow()
        {
            var window = GetWindow<AchievementNotificationWizard>();
            window.titleContent = new GUIContent("Achievement Notification");
            window.minSize = new Vector2(400, 200);
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Label("Achievement Notification Setup", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            EditorGUILayout.HelpBox(
                "Cree une notification de succes style Steam en bas a droite.\n\n" +
                "La notification apparait automatiquement quand un succes est debloque.",
                MessageType.Info);
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("CREER LA NOTIFICATION", GUILayout.Height(50)))
            {
                CreateNotification();
            }
        }

        private void CreateNotification()
        {
            // Trouver ou creer le Canvas
            Canvas canvas = FindCanvasInScene();
            
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Erreur", 
                    "Aucun Canvas trouve dans la scene!\n\n" +
                    "Ouvre une scene avec un Canvas ou cree-en un d'abord.", 
                    "OK");
                return;
            }
            
            // Creer la notification
            GameObject notificationGO = CreateNotificationUI(canvas.transform);
            
            // Selectionner
            Selection.activeGameObject = notificationGO;
            
            EditorUtility.DisplayDialog("Succes", 
                "Notification de succes creee !\n\n" +
                "La notification est maintenant dans le Canvas.\n" +
                "Elle s'affichera automatiquement quand un succes est debloque.", 
                "OK");
        }

        private Canvas FindCanvasInScene()
        {
            // Chercher un Canvas existant
            Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            
            if (canvases.Length > 0)
            {
                return canvases[0];
            }
            
            return null;
        }

        private GameObject CreateNotificationUI(Transform parent)
        {
            // Root
            GameObject rootGO = new GameObject("AchievementNotification");
            rootGO.transform.SetParent(parent, false);
            
            RectTransform rootRect = rootGO.AddComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(1f, 0f); // Bas droite
            rootRect.anchorMax = new Vector2(1f, 0f);
            rootRect.pivot = new Vector2(1f, 0f);
            rootRect.anchoredPosition = new Vector2(-20f, 20f);
            rootRect.sizeDelta = new Vector2(400f, 120f);
            
            CanvasGroup canvasGroup = rootGO.AddComponent<CanvasGroup>();
            
            // Background
            Image bgImage = rootGO.AddComponent<Image>();
            bgImage.color = new Color(0.15f, 0.15f, 0.15f, 0.95f);
            
            // Icon
            GameObject iconGO = new GameObject("Icon");
            iconGO.transform.SetParent(rootGO.transform, false);
            
            RectTransform iconRect = iconGO.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0f, 0.5f);
            iconRect.anchorMax = new Vector2(0f, 0.5f);
            iconRect.pivot = new Vector2(0f, 0.5f);
            iconRect.anchoredPosition = new Vector2(20f, 0f);
            iconRect.sizeDelta = new Vector2(80f, 80f);
            
            Image iconImage = iconGO.AddComponent<Image>();
            iconImage.color = new Color(0.72f, 0.58f, 0.96f, 1f);
            
            // Text Container
            GameObject textContainerGO = new GameObject("TextContainer");
            textContainerGO.transform.SetParent(rootGO.transform, false);
            
            RectTransform textContainerRect = textContainerGO.AddComponent<RectTransform>();
            textContainerRect.anchorMin = new Vector2(0f, 0f);
            textContainerRect.anchorMax = new Vector2(1f, 1f);
            textContainerRect.offsetMin = new Vector2(120f, 10f);
            textContainerRect.offsetMax = new Vector2(-10f, -10f);
            
            VerticalLayoutGroup textLayout = textContainerGO.AddComponent<VerticalLayoutGroup>();
            textLayout.childAlignment = TextAnchor.MiddleLeft;
            textLayout.spacing = 5f;
            textLayout.childControlWidth = true;
            textLayout.childControlHeight = false;
            textLayout.childForceExpandWidth = true;
            textLayout.childForceExpandHeight = false;
            
            // Title Text
            GameObject titleGO = new GameObject("TitleText");
            titleGO.transform.SetParent(textContainerGO.transform, false);
            
            TMP_Text titleText = titleGO.AddComponent<TextMeshProUGUI>();
            titleText.text = "Succès débloqué !";
            titleText.fontSize = 18;
            titleText.fontStyle = FontStyles.Bold;
            titleText.color = new Color(0.72f, 0.58f, 0.96f, 1f);
            titleText.alignment = TextAlignmentOptions.Left;
            
            // Achievement Name Text
            GameObject nameGO = new GameObject("AchievementNameText");
            nameGO.transform.SetParent(textContainerGO.transform, false);
            
            TMP_Text nameText = nameGO.AddComponent<TextMeshProUGUI>();
            nameText.text = "Nom du succès";
            nameText.fontSize = 24;
            nameText.fontStyle = FontStyles.Bold;
            nameText.color = Color.white;
            nameText.alignment = TextAlignmentOptions.Left;
            
            // Add Component
            AchievementNotification notification = rootGO.AddComponent<AchievementNotification>();
            
            // Assign references via SerializedObject
            SerializedObject so = new SerializedObject(notification);
            so.FindProperty("notificationPanel").objectReferenceValue = rootRect;
            so.FindProperty("iconImage").objectReferenceValue = iconImage;
            so.FindProperty("titleText").objectReferenceValue = titleText;
            so.FindProperty("achievementNameText").objectReferenceValue = nameText;
            so.FindProperty("canvasGroup").objectReferenceValue = canvasGroup;
            so.ApplyModifiedProperties();
            
            Debug.Log("[AchievementNotificationWizard] Notification creee avec succes!");
            
            return rootGO;
        }
    }
}
#endif
