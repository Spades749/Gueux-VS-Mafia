using UnityEngine;

namespace UI.Achievements
{
    /// <summary>
    /// Rend le GameObject AchievementNotification persistant entre les scenes
    /// CORRIGE : Se detache du Canvas parent avant DontDestroyOnLoad
    /// </summary>
    public class AchievementNotificationPersistent : MonoBehaviour
    {
        private static AchievementNotificationPersistent instance;
        
        [Header("Debug")]
        [SerializeField] private bool showDebugLogs = true;
        
        private void Awake()
        {
            if (showDebugLogs)
            {
                Debug.Log("[AchievementNotificationPersistent] ===== AWAKE =====");
                Debug.Log($"[AchievementNotificationPersistent] GameObject: {gameObject.name}");
                Debug.Log($"[AchievementNotificationPersistent] Parent: {(transform.parent != null ? transform.parent.name : "NULL")}");
            }
            
            // Si une instance existe déjà, détruire celle-ci
            if (instance != null && instance != this)
            {
                if (showDebugLogs)
                {
                    Debug.Log($"[AchievementNotificationPersistent] Instance deja existante, destruction de {gameObject.name}");
                }
                Destroy(gameObject);
                return;
            }
            
            // Définir cette instance comme l'instance unique
            instance = this;
            
            // IMPORTANT : Detacher du parent AVANT DontDestroyOnLoad
            if (transform.parent != null)
            {
                if (showDebugLogs)
                {
                    Debug.Log($"[AchievementNotificationPersistent] Detachement du parent : {transform.parent.name}");
                }
                
                // Sauvegarder le Canvas pour garder ses proprietes
                Canvas parentCanvas = GetComponentInParent<Canvas>();
                
                // Se detacher du parent
                transform.SetParent(null);
                
                // Ajouter un Canvas si necessaire (pour que le RectTransform fonctionne)
                if (GetComponent<Canvas>() == null)
                {
                    Canvas ownCanvas = gameObject.AddComponent<Canvas>();
                    ownCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    ownCanvas.overrideSorting = true; // IMPORTANT
                    ownCanvas.sortingOrder = 999; // Toujours au-dessus
                    
                    if (showDebugLogs)
                    {
                        Debug.Log("[AchievementNotificationPersistent] Canvas propre ajoute (Screen Space Overlay, Sorting Order 999)");
                    }
                }
                
                // Ajouter GraphicRaycaster si necessaire
                if (GetComponent<UnityEngine.UI.GraphicRaycaster>() == null)
                {
                    gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                    
                    if (showDebugLogs)
                    {
                        Debug.Log("[AchievementNotificationPersistent] GraphicRaycaster ajoute");
                    }
                }
                
                if (showDebugLogs)
                {
                    Debug.Log($"[AchievementNotificationPersistent] Detache avec succes, parent actuel: {(transform.parent != null ? transform.parent.name : "NULL (root)")}");
                }
            }
            
            // Rendre persistant entre les scènes
            DontDestroyOnLoad(gameObject);
            
            if (showDebugLogs)
            {
                Debug.Log("[AchievementNotificationPersistent] DontDestroyOnLoad applique");
                Debug.Log("[AchievementNotificationPersistent] ===== NOTIFICATION PERSISTANTE =====");
            }
        }
        
        private void OnDestroy()
        {
            // Cleanup de l'instance
            if (instance == this)
            {
                instance = null;
                
                if (showDebugLogs)
                {
                    Debug.Log("[AchievementNotificationPersistent] Instance detruite");
                }
            }
        }
    }
}