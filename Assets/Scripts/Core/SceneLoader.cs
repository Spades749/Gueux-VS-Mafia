using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core
{
    /// <summary>
    /// Gestionnaire singleton pour le chargement de scenes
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
                Debug.LogError("Scene name is null or empty");
                return;
            }
            
            SceneManager.LoadScene(sceneName);
        }

        /// <summary>
        /// Charge une scene de maniere asynchrone
        /// </summary>
        public void LoadSceneAsync(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("Scene name is null or empty");
                return;
            }
            
            StartCoroutine(LoadSceneAsyncCoroutine(sceneName, LoadSceneMode.Single));
        }

        /// <summary>
        /// Charge une scene en mode additive
        /// </summary>
        public void LoadSceneAdditive(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("Scene name is null or empty");
                return;
            }
            
            if (IsSceneLoaded(sceneName))
            {
                Debug.LogWarning($"Scene {sceneName} is already loaded");
                return;
            }
            
            StartCoroutine(LoadSceneAsyncCoroutine(sceneName, LoadSceneMode.Additive));
        }

        /// <summary>
        /// Decharge une scene additive
        /// </summary>
        public void UnloadScene(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("Scene name is null or empty");
                return;
            }
            
            if (!IsSceneLoaded(sceneName))
            {
                Debug.LogWarning($"Scene {sceneName} is not loaded");
                return;
            }
            
            StartCoroutine(UnloadSceneAsyncCoroutine(sceneName));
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
        
        #endregion

        #region Private Methods
        
        private IEnumerator LoadSceneAsyncCoroutine(string sceneName, LoadSceneMode mode)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, mode);
            
            while (!asyncLoad.isDone)
            {
                yield return null;
            }
            
            Debug.Log($"Scene {sceneName} loaded in {mode} mode");
        }

        private IEnumerator UnloadSceneAsyncCoroutine(string sceneName)
        {
            AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(sceneName);
            
            while (!asyncUnload.isDone)
            {
                yield return null;
            }
            
            Debug.Log($"Scene {sceneName} unloaded");
        }
        
        #endregion
    }
}