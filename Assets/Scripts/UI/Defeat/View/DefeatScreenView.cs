using Audio;
using Player.Controller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Defeat.View
{
    /// <summary>
    /// Ecran de defaite
    /// VERSION SIMPLE : Texte s'affiche directement (pas d'animation)
    /// </summary>
    public class DefeatScreenView : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("UI References")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text defeatText;
        [SerializeField] private Button mainMenuButton;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            HideScreen();
        }

        private void OnEnable()
        {
            PlayerController.EOnPlayerDeath += OnPlayerDeath;
        }

        private void OnDisable()
        {
            PlayerController.EOnPlayerDeath -= OnPlayerDeath;
        }

        private void Start()
        {
            SetupButton();
        }

        private void OnDestroy()
        {
            CleanupButton();
        }
        
        #endregion

        #region Initialization
        
        private void SetupButton()
        {
            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);
            }
        }

        private void CleanupButton()
        {
            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
            }
        }
        
        #endregion

        #region Show/Hide
        
        private void ShowScreen()
        {
            if (canvasGroup == null)
            {
                Debug.LogError("[DefeatScreen] CanvasGroup is NULL!");
                return;
            }
            
            // Incrementer le compteur de morts
            UI.Achievements.AchievementProgressData.IncrementDeathCount();
            Debug.Log($"[DefeatScreen] Death count: {UI.Achievements.AchievementProgressData.DeathCount}");
            
            // Pause le jeu
            Time.timeScale = 0f;
            
            // Afficher
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            
            // Assurer que le texte est visible
            if (defeatText != null)
            {
                defeatText.gameObject.SetActive(true);
                defeatText.alpha = 1f;
            }
            
            Debug.Log("[DefeatScreen] DEFEAT! Screen shown");
        }

        private void HideScreen()
        {
            if (canvasGroup == null)
            {
                Debug.LogError("[DefeatScreen] CanvasGroup is NULL!");
                return;
            }
            
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        
        #endregion

        #region Event Handlers
        
        private void OnPlayerDeath()
        {
            ShowScreen();
        }

        private void OnMainMenuClicked()
        {
            PlayButtonSound();
            
            // Resume le jeu avant de changer de scene
            Time.timeScale = 1f;
            
            // Charger MainMenu
            if (Core.SceneLoader.Instance != null)
            {
                Core.SceneLoader.Instance.LoadScene("MainMenu");
            }
        }
        
        #endregion

        #region Audio
        
        private void PlayButtonSound()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
        }
        
        #endregion
    }
}