using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core
{
    /// <summary>
    /// Gestionnaire singleton pour le chargement de scenes
    /// VERSION ULTIME : Protection totale contre le spam
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        #region Singleton
        
        private static SceneLoader instance;
        
        public static SceneLoader Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("SceneLoader");
                    instance = go.AddComponent<SceneLoader>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }
        
        #endregion

        #region Private Fields
        
        // Tracking des operations en cours
        private Dictionary<string, Coroutine> activeOperations = new Dictionary<string, Coroutine>();
        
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
        }
        
        #endregion

        #region Public Methods
        
        /// <summary>
        /// Charge une scene de maniere synchrone
        /// </summary>
        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("[SceneLoader] Scene name is null or empty");
                return;
            }
            
            SceneManager.LoadScene(sceneName);
        }

        /// <summary>
        /// Charge une scene de maniere asynchrone
        /// </summary>
        public void LoadSceneAsync(string sceneName, Action onComplete = null)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("[SceneLoader] Scene name is null or empty");
                return;
            }
            
            StartCoroutine(LoadSceneAsyncCoroutine(sceneName, LoadSceneMode.Single, onComplete));
        }

        /// <summary>
        /// Charge une scene en mode additive
        /// </summary>
        public void LoadSceneAdditive(string sceneName, Action onComplete = null)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("[SceneLoader] Scene name is null or empty");
                return;
            }
            
            // Si operation en cours, ignorer
            if (activeOperations.ContainsKey(sceneName))
            {
                Debug.LogWarning($"[SceneLoader] Operation already in progress for {sceneName}, ignoring");
                return;
            }
            
            // Si deja chargee, callback direct
            if (IsSceneLoaded(sceneName))
            {
                Debug.LogWarning($"[SceneLoader] Scene {sceneName} already loaded");
                onComplete?.Invoke();
                return;
            }
            
            Coroutine coroutine = StartCoroutine(LoadSceneAdditiveCoroutine(sceneName, onComplete));
            activeOperations[sceneName] = coroutine;
        }

        /// <summary>
        /// Decharge une scene additive
        /// </summary>
        public void UnloadScene(string sceneName, Action onComplete = null)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("[SceneLoader] Scene name is null or empty");
                return;
            }
            
            // Si operation en cours, ignorer
            if (activeOperations.ContainsKey(sceneName))
            {
                Debug.LogWarning($"[SceneLoader] Operation already in progress for {sceneName}, ignoring");
                return;
            }
            
            // Si pas chargee, callback direct
            if (!IsSceneLoaded(sceneName))
            {
                Debug.LogWarning($"[SceneLoader] Scene {sceneName} not loaded");
                onComplete?.Invoke();
                return;
            }
            
            Coroutine coroutine = StartCoroutine(UnloadSceneAsyncCoroutine(sceneName, onComplete));
            activeOperations[sceneName] = coroutine;
        }

        /// <summary>
        /// Toggle une scene additive
        /// PROTECTION TOTALE : Bloque pendant toute la duree de l'operation
        /// </summary>
        public void ToggleSceneAdditive(string sceneName, Action<bool> onComplete = null)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("[SceneLoader] Scene name is null or empty");
                return;
            }
            
            // CRITIQUE : Si operation en cours, IGNORER COMPLETEMENT
            if (activeOperations.ContainsKey(sceneName))
            {
                Debug.LogWarning($"[SceneLoader] Toggle ignored: {sceneName} operation in progress");
                return;
            }
            
            // Toggle
            if (IsSceneLoaded(sceneName))
            {
                // Decharger
                Coroutine coroutine = StartCoroutine(UnloadSceneAsyncCoroutine(sceneName, () =>
                {
                    Debug.Log($"[SceneLoader] {sceneName} toggled OFF");
                    onComplete?.Invoke(false);
                }));
                activeOperations[sceneName] = coroutine;
            }
            else
            {
                // Charger
                Coroutine coroutine = StartCoroutine(LoadSceneAdditiveCoroutine(sceneName, () =>
                {
                    Debug.Log($"[SceneLoader] {sceneName} toggled ON");
                    onComplete?.Invoke(true);
                }));
                activeOperations[sceneName] = coroutine;
            }
        }

        /// <summary>
        /// Verifie si une scene est chargee
        /// </summary>
        public bool IsSceneLoaded(string sceneName)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.name == sceneName && scene.isLoaded)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Verifie si une operation est en cours pour une scene
        /// </summary>
        public bool IsOperationInProgress(string sceneName)
        {
            return activeOperations.ContainsKey(sceneName);
        }
        
        #endregion

        #region Private Methods
        
        private IEnumerator LoadSceneAsyncCoroutine(string sceneName, LoadSceneMode mode, Action onComplete = null)
        {
            Debug.Log($"[SceneLoader] Loading {sceneName}...");
            
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, mode);
            
            while (!asyncLoad.isDone)
            {
                yield return null;
            }
            
            Debug.Log($"[SceneLoader] {sceneName} loaded");
            
            onComplete?.Invoke();
        }

        private IEnumerator LoadSceneAdditiveCoroutine(string sceneName, Action onComplete = null)
        {
            Debug.Log($"[SceneLoader] Loading {sceneName} (additive)...");
            
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            
            while (!asyncLoad.isDone)
            {
                yield return null;
            }
            
            // Retirer du tracking
            activeOperations.Remove(sceneName);
            
            Debug.Log($"[SceneLoader] {sceneName} loaded successfully");
            
            onComplete?.Invoke();
        }

        private IEnumerator UnloadSceneAsyncCoroutine(string sceneName, Action onComplete = null)
        {
            Debug.Log($"[SceneLoader] Unloading {sceneName}...");
            
            AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(sceneName);
            
            while (!asyncUnload.isDone)
            {
                yield return null;
            }
            
            // Retirer du tracking
            activeOperations.Remove(sceneName);
            
            Debug.Log($"[SceneLoader] {sceneName} unloaded successfully");
            
            onComplete?.Invoke();
        }
        
        #endregion
    }
}