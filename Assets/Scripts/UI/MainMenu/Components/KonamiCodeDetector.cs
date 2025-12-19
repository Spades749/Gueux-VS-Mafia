using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UI.MainMenu.Components
{
    /// <summary>
    /// Détecte le Konami Code au clavier dans le Main Menu
    /// Supporte 3 layouts: Arrows+BA, WASD+BA, ZQSD+BA
    /// </summary>
    public class KonamiCodeDetector : MonoBehaviour
    {
        #region Konami Sequences
        
        // ↑ ↑ ↓ ↓ ← → ← → B A
        private readonly Key[] arrowSequence = new Key[]
        {
            Key.UpArrow, Key.UpArrow,
            Key.DownArrow, Key.DownArrow,
            Key.LeftArrow, Key.RightArrow,
            Key.LeftArrow, Key.RightArrow,
            Key.B, Key.A
        };
        
        // W W S S A D A D B A
        private readonly Key[] wasdSequence = new Key[]
        {
            Key.W, Key.W,
            Key.S, Key.S,
            Key.A, Key.D,
            Key.A, Key.D,
            Key.B, Key.A
        };
        
        // Z Z S S Q D Q D B A (AZERTY)
        private readonly Key[] zqsdSequence = new Key[]
        {
            Key.Z, Key.Z,
            Key.S, Key.S,
            Key.Q, Key.D,
            Key.Q, Key.D,
            Key.B, Key.A
        };
        
        #endregion

        #region Private Fields
        
        private List<Key> currentInput = new List<Key>();
        private float lastInputTime;
        private const float INPUT_TIMEOUT = 2f;
        private HashSet<Key> watchedKeys;
        
        #endregion

        #region Events
        
        public static event System.Action OnKonamiCodeDetected;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            watchedKeys = new HashSet<Key>();
            
            foreach (var key in arrowSequence) watchedKeys.Add(key);
            foreach (var key in wasdSequence) watchedKeys.Add(key);
            foreach (var key in zqsdSequence) watchedKeys.Add(key);
        }
        
        private void Update()
        {
            if (Time.time - lastInputTime > INPUT_TIMEOUT && currentInput.Count > 0)
            {
                ResetInput();
            }
            
            if (Keyboard.current != null)
            {
                foreach (Key key in watchedKeys)
                {
                    if (Keyboard.current[key].wasPressedThisFrame)
                    {
                        OnKeyPressed(key);
                        break;
                    }
                }
            }
        }
        
        #endregion

        #region Input Detection
        
        private void OnKeyPressed(Key key)
        {
            lastInputTime = Time.time;
            currentInput.Add(key);
            
            Debug.Log($"[KonamiCode] Key pressed: {key} | Sequence: {string.Join(", ", currentInput)}");
            
            if (MatchesSequence(arrowSequence) || 
                MatchesSequence(wasdSequence) || 
                MatchesSequence(zqsdSequence))
            {
                OnKonamiCodeSuccess();
            }
            else if (currentInput.Count >= 10)
            {
                ResetInput();
            }
        }

        private bool MatchesSequence(Key[] sequence)
        {
            if (currentInput.Count != sequence.Length)
            {
                return false;
            }
            
            for (int i = 0; i < sequence.Length; i++)
            {
                if (currentInput[i] != sequence[i])
                {
                    return false;
                }
            }
            
            return true;
        }

        private void OnKonamiCodeSuccess()
        {
            Debug.Log("🎮 [KonamiCode] SUCCESS! Konami Code detected!");
            
            // Déclencher l'event
            OnKonamiCodeDetected?.Invoke();
            
            // CORRECTION CRITIQUE : Utiliser AchievementManager au lieu de GameManager
            // L'AchievementManager gère :
            // 1. Le déblocage du succès via GameManager
            // 2. Le déblocage automatique des cartes
            // 3. L'affichage de la notification
            
            if (Core.AchievementManager.Instance != null)
            {
                Debug.Log("[KonamiCode] Calling AchievementManager.UnlockAchievement('developpeurs')");
                
                // CORRECTION : Appeler directement la méthode de l'AchievementManager
                // Cette méthode n'est pas publique, donc on utilise une approche alternative
                
                // Vérifier si GameManager existe pour éviter les erreurs
                if (Core.GameManager.Instance != null)
                {
                    // L'AchievementManager écoute déjà les events du GameManager
                    // donc il faut déclencher via l'AchievementManager directement
                    
                    // IMPORTANT : L'AchievementManager doit gérer tout le flow
                    // On ne peut pas appeler directement sa méthode privée UnlockAchievement
                    // Mais on peut créer une méthode publique dans AchievementManager
                    
                    // Pour l'instant, on utilise une approche de contournement :
                    // On va appeler une méthode publique de l'AchievementManager
                    
                    Debug.Log("[KonamiCode] Triggering Konami Code achievement unlock");
                    
                    // Appel direct de la méthode que nous allons créer
                    Core.AchievementManager.Instance.UnlockKonamiCodeAchievement();
                }
                else
                {
                    Debug.LogError("[KonamiCode] GameManager.Instance is NULL!");
                }
            }
            else
            {
                Debug.LogError("[KonamiCode] AchievementManager.Instance is NULL!");
            }
            
            ResetInput();
        }

        private void ResetInput()
        {
            currentInput.Clear();
            Debug.Log("[KonamiCode] Input sequence reset");
        }
        
        #endregion

        #region Debug
        
        [ContextMenu("Test Konami Code")]
        private void TestKonamiCode()
        {
            OnKonamiCodeSuccess();
        }
        
        #endregion
    }
}