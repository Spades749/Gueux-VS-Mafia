#if UNITY_EDITOR
using UI.CardCollection;
using UI.CardCollection.Components;
using UI.CardCollection.Controller;
using UI.CardCollection.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.U2D;
using TMPro;

namespace Editor
{
    /// <summary>
    /// Wizard pour corriger la scene Collection de Cartes existante
    /// </summary>
    public class CardCollectionFixWizard : EditorWindow
    {
        #region Fields
        
        private CardCollectionConfig config;
        private SpriteAtlas spriteAtlas;
        private GameObject cardPrefab;
        
        #endregion

        #region Menu Item
        
        [MenuItem("Gueux VS Mafia/Fix/Fix Card Collection Scene")]
        private static void ShowWindow()
        {
            CardCollectionFixWizard window = GetWindow<CardCollectionFixWizard>();
            window.titleContent = new GUIContent("Fix Card Collection");
            window.minSize = new Vector2(450, 350);
            window.Show();
        }
        
        #endregion

        #region GUI
        
        private void OnGUI()
        {
            GUILayout.Label("Fix Card Collection Scene", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            EditorGUILayout.HelpBox(
                "Cet outil CORRIGE la scene existante :\n\n" +
                "1. Agrandit les cartes (220x300)\n" +
                "2. Assigne le SpriteAtlas\n" +
                "3. Cree le panneau detail (carte gauche + description droite)\n" +
                "4. Reconnecte toutes les references\n\n" +
                "ATTENTION: Ouvre d'abord la scene CardCollectionMenu !", 
                MessageType.Info);
            
            GUILayout.Space(10);
            
            config = EditorGUILayout.ObjectField("Config", config, typeof(CardCollectionConfig), false) as CardCollectionConfig;
            spriteAtlas = EditorGUILayout.ObjectField("Sprite Atlas", spriteAtlas, typeof(SpriteAtlas), false) as SpriteAtlas;
            cardPrefab = EditorGUILayout.ObjectField("Prefab Carte 1", cardPrefab, typeof(GameObject), false) as GameObject;
            
            GUILayout.Space(10);
            
            if (config == null)
            {
                EditorGUILayout.HelpBox("Assigne le CardCollectionConfig", MessageType.Warning);
            }
            
            if (spriteAtlas == null)
            {
                EditorGUILayout.HelpBox("Assigne le SpriteAtlas (celui avec toutes les images de cartes)", MessageType.Warning);
            }
            
            if (cardPrefab == null)
            {
                EditorGUILayout.HelpBox("Assigne ton prefab 'Carte 1'", MessageType.Warning);
            }
            
            GUILayout.Space(10);
            
            GUI.enabled = config != null && spriteAtlas != null && cardPrefab != null;
            if (GUILayout.Button("CORRIGER LA SCENE", GUILayout.Height(50)))
            {
                FixScene();
            }
            GUI.enabled = true;
        }
        
        #endregion

        #region Scene Fix
        
        private void FixScene()
        {
            Debug.Log("=== FIX CARD COLLECTION SCENE ===");
            
            // Verifier qu'on est bien dans la bonne scene
            if (!EditorSceneManager.GetActiveScene().name.Contains("CardCollection"))
            {
                EditorUtility.DisplayDialog("Erreur", 
                    "Ouvre d'abord la scene CardCollectionMenu.unity !", 
                    "OK");
                return;
            }
            
            // 1. Mettre a jour le Config
            UpdateConfig();
            
            // 2. Recreer le prefab de carte
            RecreateCardPrefab();
            
            // 3. Assigner le SpriteAtlas dans la View
            AssignSpriteAtlas();
            
            // 4. Creer le panneau detail
            CreateDetailPanel();
            
            // Sauvegarder
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            
            Debug.Log("=== FIX TERMINE ===");
            
            EditorUtility.DisplayDialog("Scene corrigee", 
                "Corrections appliquees !\n\n" +
                "1. Cartes agrandies (220x300)\n" +
                "2. SpriteAtlas assigne\n" +
                "3. Panneau detail cree\n\n" +
                "LANCE LA SCENE pour tester !", 
                "OK");
        }
        
        #endregion

        #region Config Update
        
        private void UpdateConfig()
        {
            Debug.Log("[Fix] Mise a jour du Config");
            
            SerializedObject so = new SerializedObject(config);
            so.FindProperty("cardWidth").floatValue = 220f;
            so.FindProperty("cardHeight").floatValue = 300f;
            so.ApplyModifiedProperties();
            
            Debug.Log("[Fix] Config mis a jour: 220x300");
        }
        
        #endregion

        #region Card Prefab
        
        private void RecreateCardPrefab()
        {
            Debug.Log("[Fix] Recreation du prefab de carte");
            
            // Trouver le prefab existant
            CollectionCard existingPrefab = FindPrefabInScene();
            
            if (existingPrefab == null)
            {
                Debug.LogWarning("[Fix] Prefab CollectionCard non trouve, on le cree");
                CreateNewCardPrefab();
                return;
            }
            
            // Mettre a jour le prefab existant
            UpdateCardPrefab(existingPrefab);
        }

        private CollectionCard FindPrefabInScene()
        {
            // Chercher dans les assets
            string[] guids = AssetDatabase.FindAssets("t:Prefab CollectionCard");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                return prefabAsset?.GetComponent<CollectionCard>();
            }
            return null;
        }

        private void CreateNewCardPrefab()
        {
            GameObject cardGO = new GameObject("CollectionCard");
            
            RectTransform rect = cardGO.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(220f, 300f);
            
            // Background
            Image cardBg = cardGO.AddComponent<Image>();
            cardBg.color = config.CardBackgroundColor;
            
            Outline outline = cardGO.AddComponent<Outline>();
            outline.effectColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            outline.effectDistance = new Vector2(2, -2);
            outline.enabled = false;
            
            // Card Image
            GameObject imageGO = new GameObject("CardImage");
            imageGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform imageRect = imageGO.AddComponent<RectTransform>();
            imageRect.anchorMin = new Vector2(0.5f, 1);
            imageRect.anchorMax = new Vector2(0.5f, 1);
            imageRect.pivot = new Vector2(0.5f, 1);
            imageRect.anchoredPosition = new Vector2(0, -20);
            imageRect.sizeDelta = new Vector2(180, 180);
            
            Image cardImg = imageGO.AddComponent<Image>();
            cardImg.color = new Color(0.8f, 0.8f, 0.8f, 1f);
            
            // Card Name
            GameObject nameGO = new GameObject("CardName");
            nameGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform nameRect = nameGO.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0);
            nameRect.anchorMax = new Vector2(1, 0);
            nameRect.pivot = new Vector2(0.5f, 0);
            nameRect.anchoredPosition = new Vector2(0, 20);
            nameRect.sizeDelta = new Vector2(-20, 40);
            
            TMP_Text nameText = nameGO.AddComponent<TextMeshProUGUI>();
            nameText.text = "Card Name";
            nameText.fontSize = 20;
            nameText.fontStyle = FontStyles.Bold;
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.color = config.TextColor;
            
            // Lock Overlay
            GameObject overlayGO = new GameObject("LockOverlay");
            overlayGO.transform.SetParent(cardGO.transform, false);
            
            RectTransform overlayRect = overlayGO.AddComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.sizeDelta = Vector2.zero;
            
            Image overlayImg = overlayGO.AddComponent<Image>();
            overlayImg.color = new Color(0f, 0f, 0f, 1f);
            
            // Lock Text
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
            
            // Component
            CollectionCard card = cardGO.AddComponent<CollectionCard>();
            
            SerializedObject so = new SerializedObject(card);
            so.FindProperty("cardBackground").objectReferenceValue = cardBg;
            so.FindProperty("cardImage").objectReferenceValue = cardImg;
            so.FindProperty("lockOverlay").objectReferenceValue = overlayImg;
            so.FindProperty("lockText").objectReferenceValue = lockText;
            so.FindProperty("cardNameText").objectReferenceValue = nameText;
            so.FindProperty("glowOutline").objectReferenceValue = outline;
            so.FindProperty("config").objectReferenceValue = config;
            so.FindProperty("atlasSprites").objectReferenceValue = spriteAtlas;
            so.ApplyModifiedProperties();
            
            // Sauvegarder comme prefab
            string prefabPath = "Assets/Prefabs/CollectionCard.prefab";
            PrefabUtility.SaveAsPrefabAsset(cardGO, prefabPath);
            DestroyImmediate(cardGO);
            
            Debug.Log("[Fix] Nouveau prefab cree: " + prefabPath);
        }

        private void UpdateCardPrefab(CollectionCard prefab)
        {
            SerializedObject so = new SerializedObject(prefab);
            so.FindProperty("atlasSprites").objectReferenceValue = spriteAtlas;
            so.FindProperty("config").objectReferenceValue = config;
            so.ApplyModifiedProperties();
            
            RectTransform rect = prefab.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.sizeDelta = new Vector2(220f, 300f);
            }
            
            Debug.Log("[Fix] Prefab mis a jour");
        }
        
        #endregion

        #region Sprite Atlas Assignment
        
        private void AssignSpriteAtlas()
        {
            Debug.Log("[Fix] Assignment du SpriteAtlas");
            
            CardCollectionView view = FindObjectOfType<CardCollectionView>();
            if (view == null)
            {
                Debug.LogError("[Fix] CardCollectionView non trouve !");
                return;
            }
            
            SerializedObject so = new SerializedObject(view);
            so.FindProperty("atlasSprites").objectReferenceValue = spriteAtlas;
            so.ApplyModifiedProperties();
            
            Debug.Log("[Fix] SpriteAtlas assigne dans la View");
        }
        
        #endregion

        #region Detail Panel
        
        private void CreateDetailPanel()
        {
            Debug.Log("[Fix] Creation du panneau detail");
            
            // Chercher le canvas
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("[Fix] Canvas non trouve !");
                return;
            }
            
            // Supprimer l'ancien panneau s'il existe
            Transform oldPanel = canvas.transform.Find("CardDetailPanel");
            if (oldPanel != null)
            {
                DestroyImmediate(oldPanel.gameObject);
                Debug.Log("[Fix] Ancien panneau supprime");
            }
            
            // Creer le nouveau panneau
            GameObject panelGO = new GameObject("CardDetailPanel");
            panelGO.transform.SetParent(canvas.transform, false);
            panelGO.SetActive(false);
            
            RectTransform panelRect = panelGO.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.sizeDelta = Vector2.zero;
            
            Image panelBg = panelGO.AddComponent<Image>();
            panelBg.color = new Color(0f, 0f, 0f, 0.85f);
            
            // Container
            GameObject containerGO = new GameObject("DetailContainer");
            containerGO.transform.SetParent(panelGO.transform, false);
            
            RectTransform containerRect = containerGO.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.pivot = new Vector2(0.5f, 0.5f);
            containerRect.anchoredPosition = Vector2.zero;
            containerRect.sizeDelta = new Vector2(1200, 700);
            
            Image containerBg = containerGO.AddComponent<Image>();
            containerBg.color = new Color(0.95f, 0.95f, 0.95f, 1f);
            
            // Instancier le prefab "Carte 1" a gauche
            GameObject cardInstance = Instantiate(cardPrefab, containerGO.transform);
            cardInstance.name = "CardInstance";
            
            RectTransform cardRect = cardInstance.GetComponent<RectTransform>();
            if (cardRect != null)
            {
                cardRect.anchorMin = new Vector2(0, 0.5f);
                cardRect.anchorMax = new Vector2(0, 0.5f);
                cardRect.pivot = new Vector2(0, 0.5f);
                cardRect.anchoredPosition = new Vector2(80, 0);
                // Garder la taille originale du prefab
            }
            
            // Zone droite - Nom
            GameObject nameGO = new GameObject("CardNameText");
            nameGO.transform.SetParent(containerGO.transform, false);
            
            RectTransform nameRect = nameGO.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0.35f, 0.85f);
            nameRect.anchorMax = new Vector2(0.95f, 0.95f);
            nameRect.offsetMin = Vector2.zero;
            nameRect.offsetMax = Vector2.zero;
            
            TMP_Text nameText = nameGO.AddComponent<TextMeshProUGUI>();
            nameText.text = "Nom de la carte";
            nameText.fontSize = 48;
            nameText.fontStyle = FontStyles.Bold;
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.color = Color.black;
            
            // Zone droite - Attaque
            GameObject atkGO = new GameObject("AttackNameText");
            atkGO.transform.SetParent(containerGO.transform, false);
            
            RectTransform atkRect = atkGO.AddComponent<RectTransform>();
            atkRect.anchorMin = new Vector2(0.35f, 0.75f);
            atkRect.anchorMax = new Vector2(0.95f, 0.85f);
            atkRect.offsetMin = Vector2.zero;
            atkRect.offsetMax = Vector2.zero;
            
            TMP_Text atkText = atkGO.AddComponent<TextMeshProUGUI>();
            atkText.text = "Nom de l'attaque";
            atkText.fontSize = 32;
            atkText.alignment = TextAlignmentOptions.Center;
            atkText.color = new Color(0.3f, 0.3f, 0.3f, 1f);
            
            // Zone droite - Degats
            GameObject dmgGO = new GameObject("DamageText");
            dmgGO.transform.SetParent(containerGO.transform, false);
            
            RectTransform dmgRect = dmgGO.AddComponent<RectTransform>();
            dmgRect.anchorMin = new Vector2(0.35f, 0.65f);
            dmgRect.anchorMax = new Vector2(0.95f, 0.75f);
            dmgRect.offsetMin = Vector2.zero;
            dmgRect.offsetMax = Vector2.zero;
            
            TMP_Text dmgText = dmgGO.AddComponent<TextMeshProUGUI>();
            dmgText.text = "Degats: 50";
            dmgText.fontSize = 28;
            dmgText.fontStyle = FontStyles.Bold;
            dmgText.alignment = TextAlignmentOptions.Center;
            dmgText.color = Color.black;
            
            // Zone droite - Description
            GameObject descGO = new GameObject("DescriptionText");
            descGO.transform.SetParent(containerGO.transform, false);
            
            RectTransform descRect = descGO.AddComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0.35f, 0.2f);
            descRect.anchorMax = new Vector2(0.95f, 0.65f);
            descRect.offsetMin = new Vector2(20, 20);
            descRect.offsetMax = new Vector2(-20, -20);
            
            TMP_Text descText = descGO.AddComponent<TextMeshProUGUI>();
            descText.text = "Description de la carte ici...";
            descText.fontSize = 22;
            descText.alignment = TextAlignmentOptions.TopLeft;
            descText.enableWordWrapping = true;
            descText.color = Color.black;
            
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
            
            Button btn = btnGO.AddComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            colors.highlightedColor = config.VioletPastel;
            colors.pressedColor = config.VioletPastel * 0.8f;
            btn.colors = colors;
            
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
            
            // Assigner dans la View
            CardCollectionView view = FindObjectOfType<CardCollectionView>();
            if (view != null)
            {
                SerializedObject so = new SerializedObject(view);
                so.FindProperty("cardDetailPanel").objectReferenceValue = panelGO;
                so.FindProperty("cardPrefabInstance").objectReferenceValue = cardInstance;
                so.FindProperty("detailDescription").objectReferenceValue = descText;
                so.FindProperty("closeDetailButton").objectReferenceValue = btn;
                so.ApplyModifiedProperties();
                
                Debug.Log("[Fix] Panneau detail cree et assigne");
            }
        }
        
        #endregion
    }
}
#endif