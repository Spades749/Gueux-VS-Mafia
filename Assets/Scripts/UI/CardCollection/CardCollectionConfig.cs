using System.Collections.Generic;
using Cartes;
using UnityEngine;

namespace UI.CardCollection
{
    /// <summary>
    /// Configuration pour le menu Collection de Cartes
    /// </summary>
    [CreateAssetMenu(fileName = "CardCollectionConfig", menuName = "Gueux VS Mafia/Card Collection Config")]
    public class CardCollectionConfig : ScriptableObject
    {
        #region Card List
        
        [Header("Cards")]
        [Tooltip("Liste de toutes les cartes du jeu")]
        [SerializeField] private List<CardData> allCards = new List<CardData>();
        
        public List<CardData> AllCards => allCards;
        
        #endregion

        #region Colors
        
        [Header("Colors")]
        [SerializeField] private Color backgroundColor = new Color(0.15f, 0.15f, 0.15f, 0.95f);
        [SerializeField] private Color violetPastel = new Color(0.72f, 0.58f, 0.96f, 1f);
        [SerializeField] private Color cardBackgroundColor = Color.white;
        [SerializeField] private Color textColor = Color.black;
        [SerializeField] private Color textLockedColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        
        public Color BackgroundColor => backgroundColor;
        public Color VioletPastel => violetPastel;
        public Color CardBackgroundColor => cardBackgroundColor;
        public Color TextColor => textColor;
        public Color TextLockedColor => textLockedColor;
        
        #endregion

        #region Layout
        
        [Header("Layout - 5 cartes par rangee")]
        [SerializeField] private int cardsPerRow = 5;
        [SerializeField] private float cardWidth = 284f;
        [SerializeField] private float cardHeight = 400f;
        [SerializeField] private float horizontalSpacing = 20f;
        [SerializeField] private float verticalSpacing = 20f;
        
        public int CardsPerRow => cardsPerRow;
        public float CardWidth => cardWidth;
        public float CardHeight => cardHeight;
        public float HorizontalSpacing => horizontalSpacing;
        public float VerticalSpacing => verticalSpacing;
        
        #endregion

        #region Hover Animation
        
        [Header("Hover Animation")]
        [SerializeField] private float hoverScale = 1.08f;
        [SerializeField] private float hoverDuration = 0.2f;
        [SerializeField] private Color glowColor = new Color(0.72f, 0.58f, 0.96f, 1f);
        [SerializeField] private Vector2 glowDistance = new Vector2(0f, 0f);
        [SerializeField] private Vector2 glowSpread = new Vector2(5f, 5f);
        
        public float HoverScale => hoverScale;
        public float HoverDuration => hoverDuration;
        public Color GlowColor => glowColor;
        public Vector2 GlowDistance => glowDistance;
        public Vector2 GlowSpread => glowSpread;
        
        #endregion

        #region Detail Panel
        
        [Header("Detail Panel - Carte plus grosse")]
        [SerializeField] private float detailCardWidth = 350f;
        [SerializeField] private float detailCardHeight = 500f;
        
        public float DetailCardWidth => detailCardWidth;
        public float DetailCardHeight => detailCardHeight;
        
        /// <summary>
        /// Calcule le scale factor pour agrandir les textes proportionnellement
        /// </summary>
        public float GetDetailScaleFactor()
        {
            return detailCardWidth / cardWidth;
        }
        
        #endregion
    }
}