using UnityEngine;

namespace Core
{
    /// <summary>
    /// Gestionnaire singleton pour le Canvas de notifications
    /// Se cree automatiquement et persiste entre les scenes
    /// </summary>
    public class NotificationManager : MonoBehaviour
    {
        #region Singleton
        
        private static NotificationManager instance;
        
        public static NotificationManager Instance
        {
            get
            {
                if (instance == null)
                {
                    CreateNotificationCanvas();
                }
                return instance;
            }
        }
        
        #endregion

        #region Properties
        
        public Canvas NotificationCanvas { get; private set; }
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            Debug.Log("[NotificationManager] Initialized and persistent");
        }
        
        #endregion

        #region Initialization
        
        /// <summary>
        /// Cree le Canvas de notifications persistant
        /// </summary>
        private static void CreateNotificationCanvas()
        {
            // Verifier si existe deja
            NotificationManager existing = FindAnyObjectByType<NotificationManager>();
            if (existing != null)
            {
                instance = existing;
                return;
            }
            
            // Creer le GameObject
            GameObject canvasGO = new GameObject("NotificationCanvas");
            
            // Ajouter le Canvas
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999; // Toujours au-dessus
            
            // Ajouter CanvasScaler
            UnityEngine.UI.CanvasScaler scaler = canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            
            // Ajouter GraphicRaycaster
            canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            
            // Ajouter le manager
            NotificationManager manager = canvasGO.AddComponent<NotificationManager>();
            manager.NotificationCanvas = canvas;
            
            // Rendre persistant
            DontDestroyOnLoad(canvasGO);
            
            Debug.Log("[NotificationManager] Canvas created and made persistent");
        }
        
        #endregion
    }
}
