using UI.CardCollection.Model;
using UnityEngine;

namespace UI.CardCollection.Controller
{
    /// <summary>
    /// Controller pour la collection de cartes
    /// </summary>
    public class CardCollectionController : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Configuration")]
        [SerializeField] private CardCollectionConfig config;
        
        #endregion

        #region Private Fields
        
        private CardCollectionModel model;
        
        #endregion

        #region Properties
        
        public CardCollectionConfig Config => config;
        public CardCollectionModel Model => model;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            InitializeModel();
        }
        
        #endregion

        #region Initialization
        
        /// <summary>
        /// Initialise le model
        /// </summary>
        private void InitializeModel()
        {
            if (config == null)
            {
                Debug.LogError("[CardCollectionController] Config is null!");
                return;
            }
    
            model = new CardCollectionModel(config.AllCards);
    
            Debug.Log($"[CardCollectionController] Model initialized with {model.GetUnlockedCount()}/{model.GetTotalCount()} unlocked cards");
        }
        
        #endregion
    }
}